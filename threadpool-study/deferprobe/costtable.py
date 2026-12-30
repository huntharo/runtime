import re,sys
arms={}; cur=None
for l in open(sys.argv[1]):
    l=l.rstrip()
    if l.startswith('== '): cur=l[3:]; arms[cur]=[]; continue
    arms[cur].append(l)
names=list(arms)
n=max(len(v) for v in arms.values())
def key(l):
    for pat in (r'(chains=\d+\s+links=\d+ work=\S+ local=\S+)', r'(fork-join rounds=\d+ work=\S+)', r'(burst( from a worker)? items=\d+ work=\S+)'):
        m=re.match(pat,l)
        if m: return m.group(1)
    return l[:30]
def val(l):
    m=re.search(r'cpus=(\S+) items/s=(\d+)',l)
    if m: return f"{float(m.group(1)):5.2f} cpus {int(m.group(2))/1000:6.0f}k/s"
    m=re.search(r'per round=(\d+)us',l)
    if m: return f"{m.group(1)} us/round"
    m=re.search(r'wall=(\S+)ms cpu=(\d+)ms',l)
    if m: return f"wall {m.group(1)} ms cpu {m.group(2)}"
    return ''
print(' '*46+' | '.join(f"{a:22s}" for a in names))
for i in range(1,n):
    row=[arms[a][i] if i<len(arms[a]) else '' for a in names]
    print(f"{key(row[0]):44s}  "+' | '.join(f"{val(r):22s}" for r in row))
