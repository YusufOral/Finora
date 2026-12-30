const test = require("node:test");
const assert = require("node:assert/strict");
const fs = require("node:fs"),
  path = require("node:path"),
  os = require("node:os");
const open = require("./book.cjs");
test("Windows kayıtları ve tercihler yeniden açıldığında korunur", async () => {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), "finora-"));
  const file = path.join(dir, "test.db");
  let db = open(file);
  try {
    const month = "2026-12",
      date = month + "-01";
    const bank = (await db.act({ op: "wallet", name: "Banka" })).wallets[1].id;
    const row = {
      op: "entry",
      month,
      date,
      wallet: "cash",
      note: "Öğrenci",
      category: "Burs",
      kind: "in",
      amount: "3000",
    };
    await db.act(row);
    await db.act({ ...row, kind: "out", category: "Yemek", amount: "125,50" });
    await db.act({ ...row, kind: "move", amount: "500", dest: bank });
    await db.act({ op: "profile", nick: "Çağrı", dark: true });
    await db.act({
      op: "plan",
      kind: "goal",
      date,
      name: "Gezi",
      amount: "500",
      saved: "50",
    });
    db.close();
    db = open(file);
    const d = await db.act({ month });
    assert.equal(d.nick, "Çağrı");
    assert.equal(d.dark, 1);
    assert.equal(d.plans[0].saved, 5000);
    assert.equal(d.expense, 12550);
    assert.equal(d.balances.find((w) => w.id === "cash").total, 237450);
    assert.equal(d.balances.find((w) => w.id === bank).total, 50000);
    assert.equal(
      (await db.act({ ...row, id: d.rows[0].id, amount: "200" })).rows.length,
      3,
    );
    assert.equal(
      (await db.act({ op: "remove", id: d.rows[0].id })).rows.length,
      2,
    );
  } finally {
    db.close();
    fs.unlinkSync(file);
    fs.rmdirSync(dir);
  }
});
test("Windows aynı aya ikinci bütçeyi kaydetmez", async () => {
  const db = open(":memory:");
  const p = {
    op: "plan",
    kind: "limit",
    date: "2026-12-01",
    name: "Aralık",
    amount: "1200",
  };
  try {
    await db.act(p);
    await assert.rejects(db.act(p), /bütçeyi/);
  } finally {
    db.close();
  }
});
