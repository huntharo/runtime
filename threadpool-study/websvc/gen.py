#!/usr/bin/env python3
"""Generate the "database" file and crush-driver plans, with expected replies computed here, independently of the service.
usage: gen.py OUTDIR RECORD_BYTES [RECORDS]
Writes OUTDIR/orders-<RECORD_BYTES>.db and OUTDIR/routes-<RECORD_BYTES>.json (16 fixtures)."""
import json, os, random, sys
out, rec = sys.argv[1], int(sys.argv[2]); records = int(sys.argv[3]) if len(sys.argv) > 3 else 4096
rng = random.Random(20261229 + rec)
os.makedirs(out, exist_ok=True)
dumps = lambda o: json.dumps(o, separators=(",", ":"))
profiles = []
with open(f"{out}/orders-{rec}.db", "wb") as f:
    for pid in range(records):
        p = {"profileId": pid, "taxBp": rng.randrange(0, 1200), "memberDiscountBp": rng.randrange(100, 2500), "prices": []}
        used = set()
        while True:
            sku = "SKU-%04d" % rng.randrange(10000)
            if sku in used: continue
            entry = {"sku": sku, "cents": rng.randrange(99, 250000), "weight": rng.randrange(1, 50)}
            if len(dumps({**p, "prices": p["prices"] + [entry]})) > rec - 2: break
            used.add(sku); p["prices"].append(entry)
        b = dumps(p).encode()
        f.write(b + b" " * (rec - len(b))); profiles.append(p)
routes = []
for k in range(16):
    p = profiles[rng.randrange(records)]
    items = [{"sku": e["sku"], "quantity": rng.randrange(1, 12)} for e in rng.sample(p["prices"], 8)]
    order = {"id": 1000 + k, "profile": p["profileId"], "member": k % 2 == 0, "items": items}
    price = {e["sku"]: e["cents"] for e in p["prices"]}
    lines = [{"sku": i["sku"], "quantity": i["quantity"], "cents": price[i["sku"]] * i["quantity"]} for i in items]
    subtotal = sum(l["cents"] for l in lines)
    discount = subtotal * p["memberDiscountBp"] // 10000 if order["member"] else 0
    tax = (subtotal - discount) * p["taxBp"] // 10000
    reply = {"id": order["id"], "profile": order["profile"], "lines": lines, "subtotal": subtotal, "discount": discount, "tax": tax, "total": subtotal - discount + tax}
    routes.append({"path": "/order", "request": dumps(order), "response": dumps(reply)})
json.dump(routes, open(f"{out}/routes-{rec}.json", "w"))
print(f"records={records} record_bytes={rec} prices_per_record~{len(profiles[0]['prices'])} request_bytes={len(routes[0]['request'])} response_bytes={len(routes[0]['response'])}")
