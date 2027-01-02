import sys,json
def rd(p): return [l.rstrip('\n').split('\t',1) for l in open(p,encoding='utf8')]
a=rd('/tmp/js.txt'); b=dict(rd('/tmp/cs.txt')); same=close=0; bad=[]
def near(x,y,p=''):
    if type(x)==type(y)==dict:
        if list(x)!=list(y): return p+' names '+str([k for k in list(x)+list(y) if k not in x or k not in y][:4] or 'order')
        for k in x:
            r=near(x[k],y[k],p+'.'+k)
            if r: return r
        return ''
    if type(x)==type(y)==list:
        if len(x)!=len(y): return f'{p} length {len(x)} {len(y)}'
        for i in range(len(x)):
            r=near(x[i],y[i],f'{p}[{i}]')
            if r: return r
        return ''
    if isinstance(x,(int,float)) and isinstance(y,(int,float)) and not isinstance(x,bool): return '' if abs(x-y)<=1e-9*max(1,abs(x),abs(y)) else f'{p} {x} {y}'
    if isinstance(x,str) and isinstance(y,str) and x!=y:
        try:
            m,e=x.split('e');n,f=y.split('e')
            if e==f and abs(float(m)-float(n))<1e-7: return ''
        except Exception: pass
    return '' if x==y else f'{p} {str(x)[:60]} | {str(y)[:60]}'
for k,v in a:
    w=b.get(k)
    if w==v: same+=1; continue
    if w is None: bad.append((k,'missing')); continue
    try: r=near(json.loads(v),json.loads(w))
    except Exception: r=f'{v[:70]} | {w[:70]}'
    if r=='': close+=1
    else: bad.append((k,r))
print('exactly the same',same,'| same to 9 digits',close,'| different',len(bad),'of',len(a)); [print(' ',k,'->',r[:190]) for k,r in bad[:int(sys.argv[1]) if len(sys.argv)>1 else 25]]
