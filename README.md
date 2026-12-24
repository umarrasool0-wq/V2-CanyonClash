# Mob Control "Canyon Clash": V2 deliverables

A second playable ad for Mob Control, built in Unity with Luna (Unity Playworks) from the game's own assets.
It uses the same controller and mechanics as V1 "Bridge Rush" (hold to fire a crowd from a cannon, gates
multiply it, champions, towers), on a new level: a canyon path split into lanes by walls, an x10 gate behind
crates, big purple **Brutes**, wide gate pairs, and a boss fortress. This folder holds V2, in the 4 store
redirections, for all 9 networks.

## What's in this folder

| Folder | Contents |
|---|---|
| `1_Concept/` | `CONCEPT_CARD_V2.png` / `.pdf` (one-page concept card) and `PORTAL_FORM.md` (the text for each field of the portal's concept form). |
| `2_Portal_assets/` | `MobControl_V2_CanyonClash_gameplay.mp4`: 29.2 s gameplay recording (1080x1920, with sound). `screenshots/`: 1080x1920 stills of the flow. |
| `3_Exports/V2/` | The playable files: 4 redirections x 9 networks = 36 files, one folder per network (below). |
| `4_Source/` | The full Unity project, unzipped (V1 and V2 share it). Build steps and every parameter are in `PARAMETERS.md` and `CROWD_README.md` in the project root. |

## The level

| Round | What the player sees | Played? |
|---|---|---|
| 1 | Canyon split in 3 lanes by walls. Left: x3 then a sliding skull gate. Middle: x2 then x2. Right: crates guarding a gold **x10 MEGA** gate. Enemy tower (700) sends red squads and Brutes. | Yes |
| 2 | Sliding x2 / x4 gate pair, spikes, x3 / skull pair, three crates (40). Tower (800) attacks faster with more Brutes. | Yes |
| 3 | Boss fortress with turrets and the **RED WARLORD** (1500). | **Never.** Arriving here opens the store. |

**Brutes** are big horned purple enemies with a health bar. They take many hits, push through crates, and
cost two lives if they reach the cannon; a champion knocks one out in one hit.

Round 1 difficulty was tuned and approved: not easy, not hard.

## Exports

One folder per network, each with the same 4 redirections. The network is in every file name.

| Folder | Files | Format | Store call |
|---|---|---|---|
| `UnityAds/` | `V2_R*_unityads.html` | single HTML, MRAID 3.0 (Luna's own export) | `mraid.open()` |
| `AppLovin/` | `V2_R*_applovin.html` | single HTML, MRAID 2.0 | `mraid.open()` |
| `ironSource/` | `V2_R*_ironsource.html` | single HTML, MRAID 2.0 (with the `mraid.js` tag) | `mraid.open()` |
| `Moloco/` | `V2_R*_moloco.html` | single HTML, MRAID 2.0 | `mraid.open()` |
| `Snapchat/` | `V2_R*_snapchat.html` | single HTML, MRAID 2.0 | `mraid.open()` |
| `Meta/` | `V2_R*_meta.html` | single HTML, no MRAID, under 2 MB | `FbPlayableAd.onCTAClick()` |
| `Google/` | `V2_R*_google.zip` | zip with `index.html`, `ad.orientation` tag and Google's `exitapi.js` | `ExitApi.exit()` |
| `TikTok/` | `V2_R*_tiktok.zip` | zip with `index.html` + `config.json` (orientation), TikTok Playable SDK | `window.openAppStore()` |
| `Mintegral/` | `V2_R*_mintegral.zip` | zip; zip, folder and HTML share one name | `window.install()`, plus `gameReady()` / `gameEnd()` |

Google, TikTok and Mintegral only accept zip uploads; each zip holds the same single self-contained HTML.
Every file is 1.5 to 1.7 MB (all networks allow 5 MB; Meta's 2 MB cap is met).

### The 4 redirections

| File | Redirection | What happens |
|---|---|---|
| `V2_R0_CTA_only_*` | CTA only | The first tap anywhere opens the store and shows the end card. Nothing is played. |
| `V2_R1_end_of_round_1_*` | End of the first level | Round 1 is played. Win it and the store opens with the end card. |
| `V2_R2_win_or_fail_*` | On win or fail (base) | Rounds 1 and 2 are played. Arriving at the fortress, the store opens ("BEAT THE RED WARLORD!"). |
| `V2_R3_after_40s_*` | Long play, 40 s+ | Rounds 1 and 2 are played. The store opens at 40 s, or at the fortress if the player gets there first. |

All 4 have 3 rounds; round 3 (the fortress) is only ever the store moment.

**A lost round** (redirections 1 to 3) stops play and shows the fail popup, "SO CLOSE! PLAY THE FULL GAME",
with the DOWNLOAD button. The store opens only when the player taps it.

Every end card has the same DOWNLOAD button, and a DOWNLOAD button sits top left during play.
Store links: App Store `id1562817072`, Google Play `com.vincentb.MobControl`.

## How it was made and checked

- Luna: app **Mob Control**, concept **MobControl_V2_CanyonClash**, 4 creatives `V2_R0_CTA_only`,
  `V2_R1_end_of_round_1`, `V2_R2_win_or_fail`, `V2_R3_after_40s` (all in Draft).
  The Unity Ads files come from Luna.
- Luna's free plan exports Unity Ads only. The other 8 networks are made from the Unity Ads files by
  `Tools/make_network_exports.py` (in the project): the game is the same, and only the network code at the
  end of the page is swapped for each network's own (table above).
- **Self-test, all 36 files passed:** each file was opened in a browser with that network's API stubbed.
  The game starts with no errors; in "CTA only" the first tap calls the network's store function; in the
  other 3, a lost round shows the fail popup without opening the store, and DOWNLOAD then calls the
  network's store function (and, for Mintegral, `gameReady` and `gameEnd` are called).
- In the Unity project, **Crowd Cannon > Rebuild V2 Scene (Canyon Clash)** builds the level and the V2
  self-test checks the layout, x10 gate, Brutes, the round difficulty (a good player clears rounds 1 and 2,
  an idle player loses) and all 4 redirections. It passes.

## Brief checklist

| Brief | Status |
|---|---|
| Source code: full project, build steps, README of its parameters | `4_Source`; `PARAMETERS.md` and `CROWD_README.md` |
| Exports: 4 redirections for AppLovin, Unity Ads, ironSource, Google, Meta, TikTok, Snapchat, Moloco, Mintegral | `3_Exports/V2`, 36 files |
| One self-contained file per network, under 5 MB | Yes, 1.5 to 1.7 MB |
| Sound only after the first tap | Yes |
| 20 to 30 s screen recording | `2_Portal_assets/MobControl_V2_CanyonClash_gameplay.mp4` (29.2 s) |

## Before going live

- **Not yet checked in the networks' own tools.** Recommended: AppLovin playable preview,
  the Google Ads HTML5 Validator, and Mintegral's playable test tool.
- In redirections 1, 2 and 3 the store opens by itself at the redirection moment, as the brief describes.
  Mintegral and Unity Ads ask for store redirects to follow a tap, so their review may reject those three;
  if so, the game can show the end card there and open the store on the tap instead (one setting in code).

## About this clean copy

- The source zip in `4_Source` holds only what the V2 level uses. Other versions' files and unused original art were removed.
- Open `Assets/CrowdCannon/Scenes/CrowdCannonV2.unity` to play or build.
- The **Crowd Cannon** editor menu (rebuild scene, self-test, recorder) and its original art are not included, so ignore steps in `PARAMETERS.md` and `CROWD_README.md` that use them. They are in the original full source zip.
- **Opens without Luna.** A small stand-in (`Assets/CrowdCannon/Editor/LunaStandIn`) replaces the plugin so the level plays in the Editor. To build the ad, install Luna 6.1.1 and add this line under `dependencies` in `Packages/manifest.json`, with your own path: `"uk.lunalabs.luna": "file:C:/LUNA/6.1.1/scripts",`. The stand-in then switches itself off.
