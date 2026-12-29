// Atlas compiler for Plumhollow. Inputs are independently painted RGBA sprite sheets.
// Keep layout keys stable for WorldArt, saved households, story scenes and the minimap.
const fs=require('node:fs'), path=require('node:path'), sharp=require('sharp')
const out=path.join(__dirname,'../../../Assets/Resources/PixelArt')
const from=name=>path.join(__dirname,'plum_sources',name+'.png')
const file=name=>path.join(out,name)
const grids={
  merchants:[4,0,485,887], villas:[4,0,468,887], quays:[2,0,302,596,933,1254],
  cast:[4,0,350,708,1086],walk:[4,0,256,512,768,1024,1280,1536],
  rooms:[4,0,444,887],homes:[2,0,470,941]
}
async function sprite(sheet,num,w,h) {
  const [cols,...cuts]=grids[sheet], y=Math.floor(num/cols),x=num%cols
  const src=sharp(from(sheet))
  const {width}=await src.metadata()
  const edge=n=>Math.round(n*width/cols)
  const left=edge(x),top=cuts[y]
  const tile=src.extract({left,top,width:edge(x+1)-left,height:cuts[y+1]-top})
  if(sheet==='rooms'||sheet==='homes') return tile.resize(w,h,{fit:'fill'}).png().toBuffer()
  // Trim transparent padding, including nearly transparent encoding noise.
  const {data,info}=await tile.ensureAlpha().raw().toBuffer({resolveWithObject:true})
  let l=info.width,t=info.height,r=0,b=0
  for(let i=3;i<data.length;i+=4){
    if(data[i]<55)data[i]=0
    if(data[i]<170)continue
    let u=(i>>2)%info.width,v=Math.floor((i>>2)/info.width)
    l=Math.min(l,u);t=Math.min(t,v);r=Math.max(r,u);b=Math.max(b,v)
  }
  return sharp(data,{raw:info}).extract({left:l,top:t,width:r-l+1,height:b-t+1})
    .resize(w,h,{fit:['cast','walk'].includes(sheet)?'contain':'fill',background:'#00000000',position:'south'})
    .png().toBuffer()
}
function place(list,input,left,top){list.push({input,left,top})}
function at(list,input,x,y,w,h){place(list,input,x-Math.floor(w/2),y-h)}
async function build(){
  const town=[],vale=[],actors=[],atlas=[],entries=[],people=[]
  const index=(list,key,x,y,w,h)=>list.push([key,x,y,w,h,w>>1,h-2].join(' '))
  const [pine,willow,wall,steps]=await Promise.all([[4,95,61],[5,82,83],[6,120,54],[7,78,53]].map(a=>sprite('quays',...a)))
  for(let i=0;i<8;i++){
    place(town,wall,i*120,0)
    place(town,wall,i*120,511)
  }
  for(const x of [240,480,720])at(town,steps,x,332,78,53)
  for(const x of [66,144,354,605,824,914])at(town,pine,x,148,95,61)
  for(const x of [53,906])at(town,willow,x,390,82,83)
  const shops=[[240,177,179,148],[480,177,181,175],[720,177,187,146],null,
      [120,417,166,123],[360,417,160,117],[600,417,167,125],[840,417,167,125]]
  for(const [i,pos] of shops.entries()){
    if(!pos)continue
    const [x,y,w,h]=pos
    at(town,await sprite('merchants',i,w,h),x,y,w,h)
  }
  // Reuse the town overlays at the exact world origin of FarlightWalk.
  for(const part of town)vale.push({...part,left:part.left+816,top:part.top+564})
  const homes=[[341,301,0],[966,301,1],[1570,301,2],[2100,301,3],[350,738,4],[354,978,5],[354,1322,6],
    [2210,1322,7],[2024,1322,0],[2100,978,3],[2238,738,2],[912,1322,1],[1580,1322,7],[1300,301,-1]]
  for(const [x,y,n] of homes){
    const w=n<0?186:168,h=n<0?154:n===1?180:n===5?126:140
    at(vale,await sprite(n<0?'merchants':'villas',n<0?3:n,w,h),x,y,w,h)
  }
  for(let n=0;n<8;n++){
    const i=[1,0,4,5,6,7,2,3][n]
    const x=n%2*490+970,y=Math.floor(n/2)*276
    // Side pilasters preserve the proportions of the square interior plates on a wide screen.
    const panel=await sprite('rooms',i,338,270)
    const surround=await sharp({create:{width:480,height:270,channels:4,background:'#211419'}})
      .composite([{input:await sharp(panel).resize(480,270,{fit:'fill'}).blur(6).modulate({brightness:.35}).png().toBuffer()},
        {input:panel,left:71,top:0}]).png().toBuffer()
    place(atlas,surround,x,y)
    index(entries,n===7?'plumStudy':'plumRoom'+n,x,y,480,270)
    place(actors,await sprite('cast',n,120,146),n*125,0)
    index(people,'plum'+n,n*125,0,120,146)
    for(let j=0;j<3;j++){
      const u=1000+n*86,v=j*108
      place(actors,await sprite('walk',n%4+4*(j+(n>=4?3:0)),82,102),u,v)
      index(people,'passer'+n+'-'+j,u,v,82,102)
    }
  }
  for(let i=0;i<4;i++){
    place(actors,await sprite('homes',i,480,270),480*i,350)
    index(people,'jadeHome'+i,480*i,350,480,270)
    place(actors,await sprite('quays',i,224,108),i*230,159)
    index(people,'plumBoat'+i,i*230,159,224,108)
    place(actors,await sprite('cast',8+i,82,102),i*90,630)
    index(people,'plumRower'+i,i*90,630,82,102)
  }
  for(const [i,key] of ['plumPine','plumWillow'].entries()){
    place(actors,await sprite('quays',4+i,172,128),400+i*180,630)
    index(people,key,400+i*180,630,172,128)
  }
  const blank=(width,height)=>sharp({create:{width,height,channels:4,background:'#00000000'}})
  const world=await sharp(file('PlumVale.png')).composite(vale).png().toBuffer()
  const base=await sharp(file('Plum.png')).extend({bottom:96,background:'#00000000'}).png().toBuffer()
  const packed=await sharp(base).composite([...town,...atlas]).png().toBuffer()
  fs.writeFileSync(file('PlumVale.png'),world)
  fs.writeFileSync(file('Plum.png'),packed)
  fs.appendFileSync(file('Plum.txt'),entries.join('\n')+'\n')
  await blank(1920,768).composite(actors).png().toFile(file('PlumPeople.png'))
  fs.writeFileSync(file('PlumPeople.txt'),people.join('\n')+'\n')
}
build().catch(error=>{console.error(error);process.exitCode=1})
