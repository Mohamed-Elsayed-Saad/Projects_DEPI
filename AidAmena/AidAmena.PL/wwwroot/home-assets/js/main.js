document.documentElement.classList.add('js');
// scroll reveal (staggered inside grids)
document.querySelectorAll('.sec-head,.cat-card,.how-card,.pro-card,.trust-strip,.cta-band').forEach((el,i)=>{el.setAttribute('data-reveal','');el.style.setProperty('--d',(i%4)*.08+'s')});
const io=new IntersectionObserver(es=>es.forEach(e=>{if(e.isIntersecting){e.target.classList.add('in');io.unobserve(e.target);e.target.querySelectorAll('[data-count]').forEach(count)}}),{threshold:.15});
document.querySelectorAll('[data-reveal]').forEach(el=>io.observe(el));
// count-up
function count(el){const t=+el.dataset.count,d=+(el.dataset.dec||0),s=performance.now();
 (function f(n){const p=Math.min((n-s)/1400,1),v=t*(1-Math.pow(1-p,3));el.textContent=v.toLocaleString('en',{minimumFractionDigits:d,maximumFractionDigits:d});p<1&&requestAnimationFrame(f)})(s)}
// sticky nav shadow
const nav=document.querySelector('.pubnav-wrap');addEventListener('scroll',()=>nav.classList.toggle('scrolled',scrollY>20),{passive:true});
// hero parallax on pointer
const hero=document.querySelector('.hero');
hero.addEventListener('pointermove',e=>{const r=hero.getBoundingClientRect(),x=(e.clientX-r.left)/r.width-.5,y=(e.clientY-r.top)/r.height-.5;
 hero.querySelectorAll('.float-card').forEach((c,i)=>c.style.translate=`${x*-(14+i*8)}px ${y*-(14+i*8)}px`)});
hero.addEventListener('pointerleave',()=>hero.querySelectorAll('.float-card').forEach(c=>c.style.translate=''));
// hide broken images gracefully
document.querySelectorAll('img').forEach(i=>i.addEventListener('error',()=>i.style.visibility='hidden'));
// EN / AR switch
const tr=[...document.querySelectorAll('[data-ar]')];tr.forEach(e=>e.dataset.en=e.textContent);
const phs=[...document.querySelectorAll('[data-ar-ph]')];phs.forEach(e=>e.dataset.enPh=e.placeholder);
function setLang(l){const ar=l==='ar';document.documentElement.lang=l;document.documentElement.dir=ar?'rtl':'ltr';
 tr.forEach(e=>e.textContent=ar?e.dataset.ar:e.dataset.en);phs.forEach(e=>e.placeholder=ar?e.dataset.arPh:e.dataset.enPh);
 document.title=document.body.dataset[ar?'titleAr':'titleEn'];
 document.querySelectorAll('[data-lang]').forEach(b=>b.classList.toggle('active',b.dataset.lang===l));try{localStorage.setItem('lang',l)}catch(e){}}
document.querySelectorAll('[data-lang]').forEach(b=>b.addEventListener('click',()=>setLang(b.dataset.lang)));
try{const l=localStorage.getItem('lang');if(l==='ar')setLang('ar')}catch(e){}
/* v2 */
const pg=document.createElement('div');pg.className='prog';document.body.prepend(pg);
addEventListener('scroll',()=>pg.style.transform='scaleX('+scrollY/(document.documentElement.scrollHeight-innerHeight)+')',{passive:true});
document.querySelectorAll('.pro-card,.cat-card,.how-card').forEach(c=>{c.addEventListener('pointermove',e=>{const r=c.getBoundingClientRect(),x=(e.clientX-r.left)/r.width-.5,y=(e.clientY-r.top)/r.height-.5;c.style.transform=`perspective(700px) rotateX(${-y*7}deg) rotateY(${x*9}deg) translateY(-6px)`});c.addEventListener('pointerleave',()=>c.style.transform='')});
setTimeout(()=>document.querySelectorAll('[data-reveal]').forEach(e=>e.classList.add('in')),4000);

(function(){const p=document.querySelector('.pre');if(!p)return;const h=()=>{p.style.transition='opacity .5s';p.style.opacity='0';setTimeout(()=>p.classList.add('gone'),550)};
if(document.readyState==='complete')setTimeout(h,500);else addEventListener('load',()=>setTimeout(h,500));setTimeout(()=>p.classList.add('gone'),2500)})();
