# NPC Dialogue & Heart Events — Design Document
**Fantasy Merchant** | Version 1.0

> Based on Character Core sheet + Heart milestone structure

---

## Dialogue System Overview

Each NPC has dialogue lines grouped by **heart stage**.
Player talks to NPC by pressing **T** near them → triggers daily talk (+0.1 heart).
Every NPC speaks differently based on their **Character Core** personality.

### Heart Stages
| Hearts | Stage | Feel |
|---|---|---|
| 0–2 ❤️ | Stranger | Funny, world-building, personality establishment |
| 3–5 ❤️ | Friend | Warmth, personal sharing, inside jokes |
| 6–8 ❤️ | Close Friend | Vulnerability, emotional depth, romantic tension |
| 9–10 🩷 | Romantic | Caring, intimate, future-oriented |
| Married 💍 | Partner | Domestic chaos, comfortable, funny married energy |

### Heart Events (Cutscene / Special Dialogue)
| Hearts | Event Type |
|---|---|
| 2 ❤️ | Small Funny Event |
| 4 ❤️ | Personal Story |
| 6 ❤️ | Emotional Moment |
| 8 ❤️ | Romantic Shift |
| 10 🩷 | Proposal Unlock |

---

## NPC Dialogue Lines

---

### 🧑‍⚕️ Niko
**Core:** Warm father figure, quietly protects everyone
**Hidden:** Deeply worried about Puri's safety and the town

#### 0–2 Hearts (Stranger)
- "Welcome. If you need medicine, the shop's open."
- "Puri mentioned you. She talks about everyone who comes through."
- "Don't push yourself too hard out there. I've patched up enough adventurers."
- "The Ape's been around again. Business has been... interesting."

#### 3–5 Hearts (Friend)
- "You look tired. Did you sleep last night?"
- "I kept some apple tea warm. Take it — you need it more than I do."
- "Puri worries about you, you know. Not that she'd ever say it directly."
- "Some days I wonder if I made the right choice staying in this town."

#### 6–8 Hearts (Close Friend)
- "When I was your age, I thought I'd leave too. Then Puri happened."
- "I don't say this to many people... but I'm glad you're here."
- "Promise me something. Don't let this town chew you up."
- "Puri smiles more when you're around. I notice things like that."

#### 9–10 Pink Hearts (Romantic)
- "I trust you. With the shop, with this town... with Puri."
- "You came back. Good. I had a feeling you would."
- "If you're planning to stay... the town could use someone like you."
- "I made extra dinner. Just come sit down. No questions."

#### Married
- "Puri's been humming all morning. I'm pretending not to notice."
- "The Ape left a note. It says 'congratulations.' I don't know what to do with that."
- "You're part of this family now. That means apple tea whether you like it or not."

#### Heart Events
- **2 ❤️** — Niko gives you a small medicine kit "just in case." Won't explain why.
- **4 ❤️** — Niko quietly mentions he used to travel before Puri was born.
- **6 ❤️** — Niko asks you, very seriously, what your intentions are with this town.
- **8 ❤️** — Niko gives you an old family recipe. "Puri likes this one."
- **10 🩷** — Niko simply nods when you show him the wedding ring. "I know."

---

### 👩‍⚕️ Puri
**Core:** Bright and energetic, wants to adventure
**Hidden:** Bored of routine, secretly restless

#### 0–2 Hearts (Stranger)
- "Oh! You're the new one? Dad mentioned you. Or maybe I just assumed."
- "I'm Puri. I help run the pharmacy. It's exactly as exciting as it sounds."
- "Don't die in the dungeon, okay? It makes the paperwork worse."
- "Heard the Ape's after you again. Classic."

#### 3–5 Hearts (Friend)
- "You look like you need sleep AND a potion. I'll get both."
- "I saved you a cucumber. Don't ask why. Just take it."
- "I keep a list of 'people who actually talk to me.' You're on it now."
- "If the Ape chases you again, come hide here. I'll act like I don't know you."

#### 6–8 Hearts (Close Friend)
- "Sometimes I think about just... leaving. Going somewhere no one knows me."
- "I'm not sad! I'm just... seasonally restless. It's a medical condition."
- "You always come back. It's annoying. I've gotten used to it."
- "The town feels different when you're not around. Quieter. Not in a good way."

#### 9–10 Pink Hearts (Romantic)
- "You came back late. I wasn't worried. Okay I was a little worried."
- "I made food. For myself. There's just... a lot of it."
- "If you ever actually go on that big adventure... take me with you?"
- "I think I like you. Don't make it weird."

#### Married
- "The Kappa stole the cucumbers AGAIN. I'm filing a formal complaint."
- "Everyone in town bet on whether you'd come home before midnight. I bet on you."
- "I fixed the fence. Some of it. The important parts."

#### Heart Events
- **2 ❤️** — Puri trips and blames you. Then laughs. Gives you an apple.
- **4 ❤️** — Puri admits she applied to study medicine in the city once. Didn't go.
- **6 ❤️** — Puri finds you after a rough dungeon run and doesn't say anything. Just sits.
- **8 ❤️** — Puri gives you her old adventure journal. "You're allowed to read the last page."
- **10 🩷** — Puri sees the ring. "Oh. OH. Wait— is this— are you SERIOUS right now?!"

---

### 🔮 Marisa
**Core:** Mysterious, seems to know everything
**Hidden:** Afraid of attachment and loss

#### 0–2 Hearts (Stranger)
- "You want your fortune told? I already know what you'll ask."
- "The cards say you'll have an interesting week. The cards are rarely wrong."
- "I don't trust easily. But I watch carefully."
- "The Ape's shadow crossed your path recently. Interesting."

#### 3–5 Hearts (Friend)
- "You keep coming back. Most people don't."
- "I read Grilled Fish today. In the entrails. Don't ask."
- "You're less predictable than most people. I find that... refreshing."
- "I don't give warnings often. Watch the eastern road tomorrow."

#### 6–8 Hearts (Close Friend)
- "I had a friend once who knew everything about me. It didn't end well."
- "I'm not afraid of you. That's unusual."
- "Don't die. Not because I'd miss you. Just— don't."
- "When you walk in, the cards settle. I don't know what that means yet."

#### 9–10 Pink Hearts (Romantic)
- "I don't predict my own future. But lately... I've been trying."
- "You make the silence feel different."
- "I kept your reading from last week. I don't keep readings."
- "The future I see now — it has you in it. That's new."

#### Married
- "The cards said 'chaos and joy.' I thought that meant the dungeon. It meant you."
- "You left your boots by the door again. The cards did NOT warn me about this."
- "I dreamed about you last night. I'm still processing what that means."

#### Heart Events
- **2 ❤️** — Marisa gives you a reading that's oddly specific. Then denies it.
- **4 ❤️** — Marisa mentions she used to have a partner. Changes the subject immediately.
- **6 ❤️** — Marisa reads your cards and goes quiet for a long time.
- **8 ❤️** — Marisa gives you a charm. "Don't ask what it does. Just keep it."
- **10 🩷** — Marisa sees the ring. "...I saw this. Six months ago. I didn't write it down."

---

### 🐕 Marin
**Core:** Pure chaos energy
**Hidden:** Terrified of silence and being alone

#### 0–2 Hearts (Stranger)
- "HI! Oh my gosh you're new! Can I show you the dogs?!"
- "I named all thirteen of them. Want to hear all thirteen names? RIGHT NOW?"
- "The Ape yelled at me today. I gave him a dog. He left confused. Win."
- "This town is SO MUCH FUN when weird things happen and you're one of them!"

#### 3–5 Hearts (Friend)
- "I saved you a puppy visit. Premium puppy time. You're welcome."
- "You're one of my favorite people and I've known you for like two weeks!"
- "Honestly if you leave this town I'm going to be SO MAD at you."
- "I told the dogs about you. They approved. This is important information."

#### 6–8 Hearts (Close Friend)
- "Sometimes the shop gets really quiet at night and I just... sit with the dogs."
- "I'm loud because if I stop, I have to think about things. You get it?"
- "You're one of the only people who doesn't tell me to calm down. Thank you."
- "I missed you when you were in the dungeon. The dogs noticed."

#### 9–10 Pink Hearts (Romantic)
- "You walked in and I just— I stopped talking. That's never happened before."
- "I want to be loud for you. Is that weird? That's probably weird."
- "The dogs like you better than most people I've dated. That's my benchmark."
- "Don't go quiet on me, okay? I need the noise. But I want it to be your noise."

#### Married
- "One of the dogs learned to open the fridge. This is YOUR fault somehow."
- "I was going to be quiet this morning but then I remembered I don't know how."
- "I love you. Also the dogs love you. Also I made breakfast. ALSO—"

#### Heart Events
- **2 ❤️** — Marin introduces you to all thirteen dogs by full name. Takes 20 minutes.
- **4 ❤️** — Marin gets quiet for a moment and admits she moved here alone.
- **6 ❤️** — Marin cries a little. Immediately laughs. "Don't tell anyone."
- **8 ❤️** — Marin gives you a dog photo. "Her name is also Marin. After me."
- **10 🩷** — Marin sees the ring. Screams. Dogs bark. Half the town hears.

---

### 🎂 Namisa
**Core:** Town mother, nurtures everyone through food
**Hidden:** Carries everything alone, quietly exhausted

#### 0–2 Hearts (Stranger)
- "Sit down. You look hungry. Everyone looks hungry to me."
- "The cake today is apple. Take a slice. No, take two."
- "You remind me of someone. I'm not sure who yet."
- "Ayumi mentioned you. She notices things she doesn't say out loud."

#### 3–5 Hearts (Friend)
- "I kept some fried egg toast warm. Don't tell the other customers."
- "You always come in looking like the world tried to eat you."
- "Let me know if you need anything. I mean that. Anything."
- "Ayumi's been drawing more lately. I think you're part of why."

#### 6–8 Hearts (Close Friend)
- "Some days I make too much food. On purpose. So people have a reason to come back."
- "I used to dream about opening a second shop in the city. Then life happened."
- "You make this place feel lighter. I needed that without knowing I needed it."
- "I don't say this enough, but— thank you. For coming in. For staying."

#### 9–10 Pink Hearts (Romantic)
- "I made your favorite. I remember everything people like. Especially you."
- "The shop feels different when you're not here. The cakes don't rise as well."
- "I've been taking care of everyone for so long. I forgot what it feels like to be taken care of."
- "Stay a while. I'll make coffee. We don't have to talk about anything important."

#### Married
- "Ayumi keeps calling you 'the one who stayed.' I told her to stop. She won't."
- "You ate three pieces of cake. I'm not judging. I'm just noting it for science."
- "I was going to rest today. Then you walked in and somehow I made a full dinner."

#### Heart Events
- **2 ❤️** — Namisa insists you eat before leaving. Won't accept no.
- **4 ❤️** — Namisa mentions Ayumi's father briefly. Quickly changes subject.
- **6 ❤️** — Namisa closes the shop early. Just sits with you. Makes tea.
- **8 ❤️** — Namisa teaches you her grandmother's recipe. "Don't share it."
- **10 🩷** — Namisa sees the ring. Sets down her apron. Hugs you without a word.

---

### 🎨 Ayumi
**Core:** Shy, high imagination, quiet creativity
**Hidden:** Deeply insecure, but bursting with ideas

#### 0–2 Hearts (Stranger)
- "Oh— hi. Sorry, I was drawing. It's nothing. Please don't look."
- "Mom says I should talk more. I'm working on it."
- "The dungeon sounds terrifying. I've been drawing what I imagine it looks like."
- "You have an interesting face. Sorry, that was weird."

#### 3–5 Hearts (Friend)
- "I— I drew something. You don't have to like it. It's fine if you don't."
- "You're one of the only people who doesn't rush me when I talk."
- "I wrote a story about the Kappa. You're in it. As a minor character. Sorry."
- "Mom says I should show people my art more. You're the first person I'm trying with."

#### 6–8 Hearts (Close Friend)
- "Sometimes I imagine other lives. Do you ever do that?"
- "I showed Mom one of my drawings. She cried. I didn't know if that was good."
- "You make me want to draw things I can't explain yet."
- "I don't feel invisible when you're here. That's rare."

#### 9–10 Pink Hearts (Romantic)
- "I've been drawing you. Without realizing it. The pages just... end up that way."
- "I want to show you everything. All the worlds in my head."
- "You're the first person I want to see when something good happens."
- "I made something for you. It took a long time. Don't look at it while I'm here."

#### Married
- "I filled another sketchbook. You're in most of it. I'm not sorry."
- "Mom cried at the wedding. You cried too. I was the only calm one. Somehow."
- "I started a new story. It's about us. It has a good ending. I checked."

#### Heart Events
- **2 ❤️** — Ayumi accidentally shows you a drawing. Immediately hides it. It's very good.
- **4 ❤️** — Ayumi reads you a short story she wrote. Voice shaking the whole time.
- **6 ❤️** — Ayumi gives you a small sketch. "It's the dungeon. How I imagined you'd look."
- **8 ❤️** — Ayumi shows you her full sketchbook. You're on almost every page.
- **10 🩷** — Ayumi sees the ring. Goes completely silent. Then: "Can I draw this?"

---

### 🍺 Astra
**Core:** Charismatic brewery owner, life of the party
**Hidden:** Heavier past than anyone suspects

#### 0–2 Hearts (Stranger)
- "First drink's on me. House rule for people who look like they've earned it."
- "The Ape tried to drink here once. We don't talk about that."
- "You fight? I used to fight. Different kind of fighting."
- "This town has stories. I know most of them. Buy a drink, I'll share one."

#### 3–5 Hearts (Friend)
- "You're good company. Most people just drink and leave."
- "I made a special batch today. Chicken Salad Ale. Don't ask. Just drink."
- "People come here to forget. You come here to think. I like that better."
- "I'll tell you something — this town saved me. Don't tell anyone I said that."

#### 6–8 Hearts (Close Friend)
- "I wasn't always like this. Loud and... this. It took practice."
- "There was a town before this one. I don't go back."
- "You're the first person in a while I don't perform for."
- "Some nights I close up and just sit in the quiet. Don't tell my regulars."

#### 9–10 Pink Hearts (Romantic)
- "I've been running from something for years. I think I finally stopped."
- "You make the night shift feel less long."
- "I'm not easy to be around. You stayed anyway. That matters."
- "Last call's usually midnight. For you, I'll keep the lights on longer."

#### Married
- "The regulars threw us a party. I cried. They agreed to never speak of it."
- "You reorganized the brewery. It's more efficient now. I hate that you're right."
- "I wrote a toast for our wedding. Used it. Still the best thing I've ever said."

#### Heart Events
- **2 ❤️** — Astra tells a loud, ridiculous story. Laughs the hardest at himself.
- **4 ❤️** — Astra mentions a name. Doesn't explain. Changes subject fast.
- **6 ❤️** — Astra closes early. Just the two of you. He actually talks quietly.
- **8 ❤️** — Astra gives you a bottle he's been saving for "the right moment."
- **10 🩷** — Astra sees the ring. Gets suspiciously quiet. Then: "...yeah. Yeah, okay."

---

### 🍊 Rawin
**Core:** Quiet, grounded, lives with nature
**Hidden:** Afraid of losing things she loves

#### 0–2 Hearts (Stranger)
- "The oranges are good this season. Take one."
- "The river's running clear today. Good sign."
- "I don't talk much. But I listen well."
- "You move through this world like you're always looking for something."

#### 3–5 Hearts (Friend)
- "I kept the best oranges for people I actually like. You qualify now."
- "The farm teaches patience. Most people can't learn that. You might."
- "I watched you come and go for weeks before I said hello. Sorry about that."
- "I feel things deeply but slowly. It takes me a while to show it."

#### 6–8 Hearts (Close Friend)
- "I lost someone important once. The orchard helped me come back."
- "When the wind is right, this place smells like everything good I've ever known."
- "I'm afraid of losing things. That's why I hold on to what I have so carefully."
- "You're becoming one of the things I don't want to lose."

#### 9–10 Pink Hearts (Romantic)
- "I plant things knowing I might not see them fully grown. I'm okay with that now."
- "The orchard is quieter when you're not here. The oranges notice."
- "I want to show you the farm at sunrise. Just once."
- "I've been thinking about you in the quiet. That's new for me."

#### Married
- "The Kappa tried to take oranges again. I just let it. It looked like it needed them."
- "You fell asleep in the orchard yesterday. I let you. It seemed right."
- "I planted a new tree for us. It'll take years. That's the point."

#### Heart Events
- **2 ❤️** — Rawin gives you a perfect orange. Says nothing. That's the whole event.
- **4 ❤️** — Rawin tells you about the person she lost. Very briefly. Very quietly.
- **6 ❤️** — Rawin takes you to her favorite spot. Sunset. Neither of you talk much.
- **8 ❤️** — Rawin gives you a seedling. "Plant it somewhere that matters."
- **10 🩷** — Rawin sees the ring. Looks at you for a long time. "...the tree will be ready by then."

---

### 🐟 Set
**Core:** Quiet, understands nature and people
**Hidden:** Actually funny, just can't show it well

#### 0–2 Hearts (Stranger)
- "The fish are biting today. Good omen."
- "Most people walk past the fish farm. You stopped. Interesting."
- "I don't say much. But when I do, it's worth hearing."
- "Water's honest. People are complicated."

#### 3–5 Hearts (Friend)
- "I grilled extra fish. It seemed like the right thing to do."
- "You listen when I talk. Most people don't notice I'm talking."
- "The fish have names. I won't tell you which ones. You'll get attached."
- "I made a joke once. Puri laughed for three minutes. I've been chasing that feeling ever since."

#### 6–8 Hearts (Close Friend)
- "I think I'm funny. I just... can't deliver it right."
- "Some days the fish die and you just have to sit with that."
- "You make it easier to say things I've been thinking for a while."
- "I've been alone here a long time. I didn't notice until you started showing up."

#### 9–10 Pink Hearts (Romantic)
- "I had a whole speech. The fish ate the draft."
- "You make the quiet feel full instead of empty."
- "I keep finding excuses to be near the part of the farm where you walk by."
- "I'm not good at this. But I'm trying. For you."

#### Married
- "The fish were unusually calm at the wedding. I think they approved."
- "I made a joke at breakfast. You laughed. Best morning I've had in years."
- "I named one of the fish after you. It's the smart one."

#### Heart Events
- **2 ❤️** — Set tells a joke. Very deadpan. Surprisingly good.
- **4 ❤️** — Set talks about the fish like they're old friends. You realize they are.
- **6 ❤️** — Set sits with you at the water's edge at dusk. Says three meaningful things.
- **8 ❤️** — Set gives you a fishing rod he carved himself. "I'll teach you."
- **10 🩷** — Set sees the ring. Long pause. "...good. I was waiting."

---

### 🎣 Mawinie
**Core:** Hype merchant, excited about everything
**Hidden:** Afraid he doesn't matter

#### 0–2 Hearts (Stranger)
- "WELCOME! Are you here for gear? I have the BEST gear! Also I have opinions!"
- "Did you hear about the rare fish sighting? I've been tracking it for WEEKS!"
- "The dungeon's dangerous but also INCREDIBLE? Have you seen floor three?!"
- "I once sold a fishing rod to the Ape. He didn't fish. But he COULD have!"

#### 3–5 Hearts (Friend)
- "You came back! Every time you come back I feel like I matter a little more!"
- "I saved the best bait for you. Also I saved my best story. Which one first?"
- "People always look at me like I'm too much. You just... don't. Thank you."
- "I have strong opinions about grilled chicken and I will share all of them."

#### 6–8 Hearts (Close Friend)
- "Sometimes I wonder if people would notice if I just... quieted down a little."
- "I talk a lot because it means I'm still here. Does that make sense?"
- "You always look like you're actually listening. That's not nothing."
- "I care SO MUCH about everything. It's exhausting. But I don't know how to stop."

#### 9–10 Pink Hearts (Romantic)
- "You make me feel like the things I care about actually matter."
- "I've been excited about a lot of things. But lately mostly you."
- "I have a speech. It's very long. You've been warned."
- "You're the most interesting catch I've ever seen. That's a fishing metaphor. I'm keeping it."

#### Married
- "I wrote vows. They were long. The priest asked me to shorten them. I did not."
- "You're the only person who let me be exactly this loud. I will never recover from that."
- "I found a new rare fish today. I named it after us. Both our names. Hyphenated."

#### Heart Events
- **2 ❤️** — Mawinie gives you a full 10-minute presentation on fishing techniques. Slides included (hand-drawn).
- **4 ❤️** — Mawinie goes quiet for a moment. "Do you think I'm too much?" You say no.
- **6 ❤️** — Mawinie admits he moved here because someone told him he was "too loud for the city."
- **8 ❤️** — Mawinie gives you his best fishing rod. "This is a big deal. I need you to know that."
- **10 🩷** — Mawinie sees the ring. Gives the longest, most heartfelt, loudest "YES" in town history.

---

## Implementation Notes

### Files to Create (New Only)
| File | Purpose |
|---|---|
| `TalkInteraction.cs` | Press T near NPC → daily talk → +0.1 heart |
| `DialogueData.json` | All NPC dialogue lines by heart stage |
| `DialoguePanel.cs` | UI popup showing NPC name + dialogue line |
| `HeartEventSystem.cs` | Trigger special scenes at heart milestones |
| `HeartEventData.json` | Event definitions per NPC per milestone |

### Files to Touch (Minimal)
| File | Change |
|---|---|
| `NPCRelationshipSystem.cs` | Expose `GetHeartEventTriggered(npcId, heartCount)` |

### Dialogue Selection Logic
```
1. Get player's heart count with NPC
2. Select stage (0-2 / 3-5 / 6-8 / 9-10 / married)
3. Pick random line from that stage's pool
4. Show in DialoguePanel (NPC name + line)
5. Register daily talk → +0.1 heart progress
```

---

## DLC Scope (Future)
- Divorce / separation events
- Children & family storylines  
- Birthday & festival special dialogues
- Multi-day story arcs
- Voice acting hooks
