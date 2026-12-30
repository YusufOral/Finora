const { DatabaseSync } = require("node:sqlite");
const { randomUUID } = require("node:crypto");
const { mkdirSync } = require("node:fs");
const path = require("node:path");
const { report, cents, groups, day } = require("../src/model");
const { read, save } = require("../src/repo");
function open(file) {
  const conn = new DatabaseSync(file);
  conn.exec(require("../src/schema"));
  conn.exec(
    "CREATE TABLE IF NOT EXISTS prefs(id INTEGER PRIMARY KEY, nick TEXT, dark INTEGER); INSERT OR IGNORE INTO prefs VALUES(1,'',0)",
  );
  const db = {
    getAllAsync: (s) => conn.prepare(s).all(),
    getFirstAsync: (s) => conn.prepare(s).get(),
    runAsync: (s, ...args) => conn.prepare(s).run(...args),
    execAsync: (s) => conn.exec(s),
    async withExclusiveTransactionAsync(fn) {
      conn.exec("BEGIN IMMEDIATE");
      try {
        await fn(db);
        conn.exec("COMMIT");
      } catch (e) {
        conn.exec("ROLLBACK");
        throw e;
      }
    },
  };
  async function act(q) {
    let d = await read(db);
    const month = q.month || day().slice(0, 7);
    const id = q.id || randomUUID();
    if (q.op === "profile")
      db.runAsync(
        "UPDATE prefs SET nick=?,dark=?",
        q.nick.trim(),
        Number(q.dark),
      );
    if (q.op === "wallet") {
      if (d.wallets.some((w) => w.name === q.name.trim()))
        throw Error("Bu cüzdan zaten var.");
      d.wallets.push({ id, name: q.name.trim() });
    }
    if (q.op === "entry" || q.op === "remove") {
      d.rows = d.rows.filter((r) => r.id !== id);
      if (q.op === "entry")
        d.rows.unshift({
          id,
          kind: q.kind,
          wallet: q.wallet,
          dest: q.kind === "move" ? q.dest : null,
          category: q.category,
          amount: cents(q.amount),
          date: q.date,
          note: q.note.trim(),
        });
    }
    if (q.op === "plan" || q.op === "drop") {
      d.plans = d.plans.filter((p) => p.id !== id);
      if (q.op === "plan") {
        if (
          q.kind === "limit" &&
          d.plans.some(
            (p) => p.kind === "limit" && p.date.startsWith(q.date.slice(0, 7)),
          )
        )
          throw Error("Bu ay için mevcut bütçeyi düzenleyin.");
        d.plans.unshift({
          id,
          kind: q.kind,
          name: q.name.trim(),
          date: q.date,
          amount: cents(q.amount),
          saved:
            q.kind === "goal" &&
            q.saved.trim() &&
            !/^0([.,]0{1,2})?$/.test(q.saved.trim())
              ? cents(q.saved)
              : 0,
        });
      }
    }
    if (["wallet", "entry", "remove", "plan", "drop"].includes(q.op)) {
      await save(db, d);
      d = await read(db);
    }
    const { income, expense, by } = report(d.rows, month);
    const cap = d.plans.find(
      (p) => p.kind === "limit" && p.date.startsWith(month),
    );
    return {
      ...d,
      ...db.getFirstAsync("SELECT nick,dark FROM prefs"),
      groups,
      income,
      expense,
      by,
      limit: cap?.amount || 0,
      month,
    };
  }
  return { act, close: () => conn.close() };
}
module.exports = open;
if (require.main === module) {
  const test = process.argv.includes("--check");
  const dir = path.join(process.env.LOCALAPPDATA, "Finora");
  if (!test) mkdirSync(dir, { recursive: true });
  const book = open(test ? ":memory:" : path.join(dir, "finora.db"));
  (async () => {
    for await (const line of require("readline").createInterface({
      input: process.stdin,
    })) {
      try {
        console.log(
          JSON.stringify(
            await book.act(
              JSON.parse(Buffer.from(line.trim(), "base64").toString()),
            ),
          ),
        );
      } catch (e) {
        console.log(JSON.stringify({ error: e.message }));
      }
    }
    book.close();
  })();
}
