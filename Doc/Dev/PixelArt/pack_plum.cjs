// Atlas compiler for Plumhollow. Inputs are independently painted RGBA sprite sheets.
// Keep layout keys stable for WorldArt, saved households, story scenes and the minimap.
const fs=require('node:fs'), path=require('node:path'), sharp=require('sharp')
const out=path.join(__dirname,'../../../Assets/Resources/PixelArt')
const from=name=>path.join(__dirname,'plum_sources',name+'.png')
const file=name=>path.join(out,name)
const grids={
  ridge:[1,0,724],
  merchants:[4,0,485,887], villas:[4,0,468,887], quays:[2,0,302,596,933,1254],
  cast:[4,0,350,708,1086],walk:[4,0,256,512,768,1024,1280,1536],
  rooms:[4,0,444,887],homes:[2,0,470,941]
}
// Match folk.py's 34 x 46 grid. Keep a two-pixel sole margin and a fixed
// ramp budget per sprite. Point filtering in WorldArt handles display scale.
const indexed=colours=>({palette:true,colours,dither:0,effort:2})
async function sprite(sheet,num,w,h) {
  const [cols,...cuts]=grids[sheet], y=Math.floor(num/cols),x=num%cols
  const src=sharp(from(sheet))
  const {width}=await src.metadata()
  const edge=n=>Math.round(n*width/cols)
  const left=edge(x),top=cuts[y]
  const tile=src.extract({left,top,width:edge(x+1)-left,height:cuts[y+1]-top})
  if(sheet==='rooms'||sheet==='homes') return tile.resize(w,h,{fit:'fill'}).png(indexed(96)).toBuffer()
  // Trim transparent padding, including nearly transparent encoding noise.
  const {data,info}=await tile.ensureAlpha().raw().toBuffer({resolveWithObject:true})
  let l=info.width,t=info.height,r=0,b=0
  for(let i=3;i<data.length;i+=4){
    if(data[i]<55)data[i]=0
    if(data[i]<170)continue
    let u=(i>>2)%info.width,v=Math.floor((i>>2)/info.width)
    l=Math.min(l,u);t=Math.min(t,v);r=Math.max(r,u);b=Math.max(b,v)
  }
  const cut=sharp(data,{raw:info}).extract({left:l,top:t,width:r-l+1,height:b-t+1})
  if(sheet==='cast'||sheet==='walk'){
    const pixels=await cut.resize(32,40,{fit:'contain',position:'south',background:'#00000000'})
      .extend({left:1,right:1,top:4,bottom:2,background:'#00000000'}).raw().toBuffer()
    for(let a=3;a<pixels.length;a+=4)pixels[a]=pixels[a]<128?0:255
    return sharp(pixels,{raw:{width:34,height:46,channels:4}}).png(indexed(40)).toBuffer()
  }
  return cut.resize(w,h,{fit:'fill'}).png(indexed(64)).toBuffer()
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
  const ridge=await sharp(await sprite('ridge',0,412,137)).resize(824,274,{kernel:'nearest'}).png().toBuffer()
  at(vale,ridge,3060,302,824,274)
  // Keep both lantern rails intact while stretching only the paved walkway.
  const bridge=[]
  for(const [top,height,y,h] of [[503,127,0,38],[630,81,38,60],[711,155,98,43]]){
    const input=await sharp(from('ancestors')).extract({left:0,top,width:1816,height})
      .resize(284,h,{fit:'fill'}).png(indexed(48)).toBuffer()
    place(bridge,input,0,y)
  }
  const crossing=await sharp({create:{width:284,height:141,channels:4,background:'#00000000'}}).composite(bridge).png().toBuffer()
  for(const y of [350,786,1026,1370])place(vale,crossing,413,y-68)
  // Cast the foliage and portico shadows down and right, towards the street.
  const shade=await sharp(Buffer.from('<svg width="160" height="40"><ellipse cx="80" cy="20" rx="76" ry="15" fill="#251633" opacity=".36"/></svg>')).blur(3).png().toBuffer()
  const small=await sharp(shade).resize(88,24).png().toBuffer()
  const trees=await Promise.all([76,90,106].map((w,i)=>sprite('quays',4+i%2,w,[57,92,75][i])))
  function plant(x,y,i){
    const j=i%3
    place(vale,small,x-33,y-15)
    at(vale,trees[j],x,y,[76,90,106][j],[57,92,75][j])
  }
  for(let i=0;i<70;i++){
    const x=65+i*53
    if(Math.abs(x-555)>155)plant(x,1492+i*37%73,i)
  }
  for(const [left,right,bottom] of [[2460,3680,541],[2460,3680,1178],[818,1730,523],[286,420,554],[1500,1770,1252],[930,1120,1240],[1980,2250,1210]]){
    for(let x=left,i=0;x<right;x+=49,i++){
      if([240,720,1176,1416,1896,2352,2700,3160,3620].some(v=>Math.abs(v-x)<83))continue
      plant(x,bottom-54-(i*11%32),i+1)
      plant(x+6,bottom-(i*31%39),i)
    }
  }
  const homes=[[341,301,0],[966,301,1],[1570,301,2],[2100,301,3],[350,738,4],[354,978,5],[354,1322,6],
    [2210,1322,7],[2024,1322,0],[2100,978,3],[2238,738,2],[912,1322,1],[1580,1322,7],[1300,301,-1],
    [2490,303,2],[3630,303,0],[2490,738,3],[2830,738,4],[3030,738,1],[3290,738,0],[3490,738,5],[2490,978,2],[2830,978,6],[3030,978,3],[3290,978,7],[3490,978,4],[2490,1322,1],[2830,1322,0],[3030,1322,5],[3290,1322,6],[3490,1322,3]]
  for(const [x,y,n] of homes){
    const w=n<0?186:168,h=n<0?154:n===1?180:n===5?126:140
    place(vale,shade,x-70,y-24)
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
    place(actors,await sprite('cast',n,34,46),n*125,0)
    index(people,'plum'+n,n*125,0,34,46)
    for(let j=0;j<3;j++){
      const u=1000+n*86,v=j*108
      place(actors,await sprite('walk',n%4+4*(j+(n>=4?3:0)),34,46),u,v)
      index(people,'passer'+n+'-'+j,u,v,34,46)
    }
  }
  for(let i=0;i<4;i++){
    place(actors,await sprite('homes',i,480,270),480*i,350)
    index(people,'jadeHome'+i,480*i,350,480,270)
    place(actors,await sprite('quays',i,92,44),i*230,159)
    index(people,'plumBoat'+i,i*230,159,92,44)
    place(actors,await sprite('cast',8+i,34,46),i*90,630)
    index(people,'plumRower'+i,i*90,630,34,46)
  }
  for(const [i,key] of ['plumPine','plumWillow'].entries()){
    place(actors,await sprite('quays',4+i,64,48),400+i*180,630)
    index(people,key,400+i*180,630,64,48)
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
