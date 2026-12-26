// Mô phỏng nhịp kinh tế trong game-design.md. Chạy: node docs/design/economy-sim.js
// Người chơi giả lập mua nâng cấp hoàn vốn nhanh nhất và trả nợ ngay khi đủ tiền.
const acts=[
 {c:[20,15,15],g:1.7,debt:800,bill:5,jump:10},
 {c:[3000,2500,2500],g:1.75,debt:150e3,bill:300,jump:10},
 {c:[350e3,300e3,300e3],g:1.8,debt:20e6,bill:25e3,jump:10},
 {c:[45e6,38e6,38e6],g:1.8,debt:2.5e9,bill:2.5e6,jump:1}];
const eff=[1.3,1.2,1.2],max=[6,4,4];
const f=n=>n>=1e9?(n/1e9).toFixed(1)+'B':n>=1e6?(n/1e6).toFixed(1)+'M':n>=1e3?(n/1e3).toFixed(1)+'K':n.toFixed(0);
for(const [name,q,cap] of [['yeu',.7,.8],['thuong',1,1],['gioi',1.2,1.2]]){
 let s=[5,10*cap,9],m=0,day=0;const out=[];
 acts.forEach((a,i)=>{const inc=x=>Math.min(x[1],x[2])*x[0]*(1.25*q-.25)-a.bill;
  let lv=[0,0,0],d0=day,s0=[...s],i0=inc(s),dry=0,maxdry=0;
  for(;;){day++;m+=inc(s);if(day-d0>60){console.log(name,"stuck",i+1,f(inc(s)),lv);break}
   if(m>=a.debt){m-=a.debt;break}
   let n=0;for(;;){let b=null;for(let k=0;k<3;k++){if(lv[k]>=max[k])continue;const c=a.c[k]*a.g**lv[k];
      const x=[...s];x[k]*=eff[k];let dx=inc(x)-inc(s);if(dx<=0)dx=inc(s)*.12;
      if(c<=m&&(!b||dx/c>b.r))b={k,c,r:dx/c,dx}}
     if(!b||b.c/b.dx>12)break;m-=b.c;s[b.k]*=eff[b.k];lv[b.k]++;n++}
   dry=n?0:dry+1;maxdry=Math.max(maxdry,dry)}
  out.push(`  A${i+1}: ${day-d0}d inc ${f(i0)}->${f(inc(s))} price ${f(s0[0])}->${f(s[0])} served ${Math.min(s0[1],s0[2]).toFixed(0)}->${Math.min(s[1],s[2]).toFixed(0)} lv ${lv} longest no-buy ${maxdry}d`);
  s[0]*=a.jump;s[1]*=1.2;s[2]*=1.2});
 console.log(name,'days',day,'hours',(day*6/60).toFixed(1));console.log(out.join('\n'))}
const D={.6:2.6,.8:1.5,1:1,1.3:.65,1.6:.4};
for(const r of [.4,.6,.8,1,1.5,2,3]){const v=Object.keys(D).sort().map(m=>[m,Math.min(r,D[m])*(m-.25)]);const b=v.reduce((a,x)=>x[1]>a[1]?x:a);console.log('T/D',r,'best',b[0],v.map(x=>x[0]+':'+x[1].toFixed(2)).join(' '))}
