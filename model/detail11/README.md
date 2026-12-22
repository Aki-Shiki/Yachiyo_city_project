# 八千代市 3D都市モデル detail11（分割パーツ一式）

Blender 4.0.2 で作成。VRChat / Unity への取り込みを想定し、カテゴリ・1km区画ごとに
フォルダ（コレクション）分けしてあります。オブジェクトは統合していません。

## 開き方

1. 全 `.blend` ファイルを同じフォルダに置く。
2. `yachiyo-detail11-main.blend` を開く。全24パーツが相対パス（`//`）でリンクされて
   います（リンク含む163,058オブジェクト）。開くのに10分以上かかる場合があります。
   **建物と戸建て屋根の区画フォルダ（`Buildings_X*` / `Houses_Roofs_X*`）は、
   初期状態でビューレイヤーから除外されています**（全区画を一度に評価すると
   メモリ不足になるため）。アウトライナーで必要な区画フォルダの除外チェックを
   外すと表示されます。Unityへは区画フォルダ単位で取り込む想定です。
3. 個別パーツだけ開いて編集もできます。main はリンク参照なので、パーツ側の編集が
   main に反映されます。パーツのファイル名は変えないでください。

座標系: 原点 緯度35.722 / 経度140.100、x=東・y=北・単位メートル。
区画フォルダは原点(-4000,-4000)の1kmグリッド（建物 `Buildings_X{ix}_Y{iy}`、
道路 `Roads_X{ix}_Y{iy}`、森林 `Forest_X{ix}_Y{iy}` で番号対応）。

## ファイル一覧

| ファイル | バイト | MiB | オブジェクト数 | 内容 | SHA-256（先頭16桁） |
|---|---:|---:|---:|---|---|
| `yachiyo-detail11-main.blend` | 2,223,293 | 2.12 | 163,058（リンク含む） | メインファイル。全24パーツを相対パスでリンク。まずこれを開く（建物・屋根区画は初期除外） | `739efa6a3f0b379f…` |
| `yachiyo-detail11-bridges.blend` | 574,763 | 0.55 | 968 | 道路橋70橋＋橋名板（新川18橋の橋名板含む） | `5fbf07a2d996ac32…` |
| `yachiyo-detail11-buildings-1.blend` | 14,318,205 | 13.65 | 25074 | 建物（南側区画 18フォルダ、団地UV修正適用済み） | `89b63f9b7e230766…` |
| `yachiyo-detail11-buildings-2.blend` | 13,976,223 | 13.33 | 24122 | 建物（中央区画 12フォルダ、団地UV修正適用済み） | `6b74a68f11d88008…` |
| `yachiyo-detail11-buildings-3.blend` | 11,862,939 | 11.31 | 20979 | 建物（北側区画 43フォルダ、団地UV修正適用済み） | `71b68d74964553ab…` |
| `yachiyo-detail11-buildings-overlays.blend` | 6,371,263 | 6.08 | 21 | 建物オーバーレイ（ロビー帯・団地小物・テラスハウス小物等） | `5e2236dec1d9027d…` |
| `yachiyo-detail11-commercial.blend` | 719,064 | 0.69 | 536 | 商業施設の駐車場・入口まわり（detail12、534オブジェクト） | `56906ff39174ad70…` |
| `yachiyo-detail11-danchi-texture-fix-1.blend` | 375,552 | 0.36 | 46 | 団地UV修正の差し替え元46棟（建物パーツへ適用済み、参考用） | `a24c77cc0d9ba364…` |
| `yachiyo-detail11-danchi-texture-fix-2.blend` | 284,072 | 0.27 | 39 | 団地UV修正の差し替え元39棟（適用済み、参考用） | `bb0d5cf560bcf0f5…` |
| `yachiyo-detail11-danchi-texture-fix-3.blend` | 272,875 | 0.26 | 47 | 団地UV修正の差し替え元47棟（適用済み、参考用） | `b6833dbe442a241c…` |
| `yachiyo-detail11-fields.blend` | 3,770,117 | 3.60 | 2756 | 畑・田んぼ・果樹園2,566区画＋ビニールハウス188棟 | `ef84d689c5f3cb62…` |
| `yachiyo-detail11-footbridges.blend` | 814,572 | 0.78 | 261 | 歩道橋24橋（種類分けv2）＋追加歩道約17km | `e1341071fcd9282f…` |
| `yachiyo-detail11-forest.blend` | 1,445,151 | 1.38 | 418 | 森林への追加植樹56,109本（区画フォルダ129。公園園路上の106本を間引き済み） | `ef3256c1ce931b53…` |
| `yachiyo-detail11-ground-aerial.blend` | 18,112,930 | 17.27 | 25 | 市域航空写真地面＋緑地・駐車場面（旧水面は除去済み） | `d310a40d9e3067e8…` |
| `yachiyo-detail11-ground-trees.blend` | 7,388,007 | 7.05 | 57 | 土地利用地面・既存植栽・団地公園・新川護岸等（旧畑/田面は除去済み） | `10a96f5562a3551b…` |
| `yachiyo-detail11-props.blend` | 17,426,573 | 16.62 | 32904 | 小物・車・配電柱（推定配置）等。旧送電鉄塔/送電線は除去し実位置配電柱9本のみ残置 | `c37914a77ff7c878…` |
| `yachiyo-detail11-roads-north.blend` | 19,611,024 | 18.70 | 972 | 道路（北半分 iy>4、区画フォルダ104＋交差点テンプレート） | `c214cd85d5512a20…` |
| `yachiyo-detail11-roads-south.blend` | 22,390,737 | 21.35 | 1117 | 道路（南半分 iy<=4、区画フォルダ101＋交差点テンプレート） | `162da2270f616b47…` |
| `yachiyo-detail11-station-rail.blend` | 16,867,516 | 16.09 | 25 | 駅・線路・架線柱等 | `ca27db2283724f0f…` |
| `yachiyo-detail11-surroundings-terrain.blend` | 9,455,039 | 9.02 | 99 | 周辺地面（±17km航空写真＋±60km地平線、DEM起伏付き） | `26f0c22f757d5f3a…` |
| `yachiyo-detail11-towers.blend` | 1,388,498 | 1.32 | 643 | 送電鉄塔328基＋送電線313区間（約85km） | `c08e75bdf7a1fa1f…` |
| `yachiyo-detail11-houses-roofs-1.blend` | 11,406,056 | 10.88 | 15,385 | 戸建て勾配屋根（南・中央寄り15,383棟、切妻/寄棟/片流れ、屋根テクスチャ7種） | `39d15a13f7ee8304…` |
| `yachiyo-detail11-houses-roofs-2.blend` | 12,017,041 | 11.46 | 15,385 | 戸建て勾配屋根（中央15,383棟） | `7dcf0e835715bb58…` |
| `yachiyo-detail11-houses-roofs-3.blend` | 11,940,633 | 11.39 | 15,383 | 戸建て勾配屋根（北15,381棟） | `b1b665c578a9c0af…` |
| `yachiyo-detail11-missing-buildings.blend` | 1,169,634 | 1.12 | 452 | マップにあるがモデルに無かった建物450棟（GLP八千代Ⅳ等） | `d8dc1bc076ae1ade…` |
| `yachiyo-detail11-parks.blend` | 18,495,788 | 17.64 | 2,668 | 公園184・遊び場・球技場・校庭・墓地・空き地137の地面・園路・遊具・看板・フェンス等 | `41698fefd55613f3…` |
| `yachiyo-detail11-roadmarkings-stations.blend` | 1,196,654 | 1.14 | 2,729 | ゼブラ50・速度/通学路/徐行路面文字・青看板15・カーブミラー404・踏切標示・駅前標識等1,352件 | `6a586fadb22e1a6b…` |
| `yachiyo-detail11-water.blend` | 506,622 | 0.48 | 105 | 川・池の水面（テクスチャ付き103面） | `757ac67acb3bfdc8…` |

全ファイル25MiB未満（GitHubブラウザアップロード上限）です。

## フォルダ構成（main内）

- `Buildings` > 区画フォルダ73（建物69,813棟＋微小成分362）
- `Roads` > 区画フォルダ205＋`Intersection_Templates`
- `Ground_Aerial_Photo`（市域航空写真16面）、`Green_Surface`、`Ground_Landuse`、
  `Yachiyo_Trees_Detailed`（既存植栽）、`Surroundings_Ground`（周辺地面・起伏）
- `Props` ほか小物、`Station_Landmark` / `Station_Rail_Fix`
- `Pedestrian_Bridges` / `Sidewalks_Added`、`Bridges`、`Water`、
  `Transmission_Towers`、`Fields`、`Forest`、`Detail12_Commercial`
- `Houses_Roofs` > 区画フォルダ（戸建て屋根46,147棟。区画番号は建物と対応、
  初期状態で除外）、`Missing_Buildings` > 区画フォルダ（欠落建物450棟）
- `Parks` / `Vacant_Lots` / `Schoolyards` / `Cemeteries_Shrines` / `Grass_Areas`
  > 区画フォルダ、`RoadMarkings_Stations` > 区画フォルダ153
- テンプレート類（`Tree_Templates`、`Forest_Templates`、`PropsV3_Templates` 等）は
  インスタンス元なので削除しないでください（非表示になっています）。

## 重複・置き換え関係（整理済み）

- 送電鉄塔: 旧簡易鉄塔・送電線（旧 `PowerPoles_OSM` / `PowerLines_OSM`）は props から
  除去済み。実位置の配電柱9本だけ `PowerPoles_OSM_Real9` として残し、
  鉄塔は `yachiyo-detail11-towers.blend`（328基）に置き換え。
- 水面: 旧単色水面 `Yachiyo_Water` は ground-aerial から除去済み。
  新水面は `yachiyo-detail11-water.blend`。
- 畑・田: 旧 `Ground_field_furrows` / `Ground_rice_paddy` は ground-trees から除去済み。
  新区画は `yachiyo-detail11-fields.blend`。
- 団地テクスチャ: UV修正132棟は建物パーツ1〜3へ適用済み。
  `yachiyo-detail11-danchi-texture-fix-*.blend` は差し替え元（参考・再適用用）で、
  main にはリンクしていません（二重表示防止）。
- 橋: 新川18橋の構造は roads 区画内の `Detail10_Bridges` 系オブジェクト、
  橋名板と他70橋は `yachiyo-detail11-bridges.blend`。重複はありませんが、
  平面橋は既存路面の上にデッキが重なるため、Unity側で橋区間の路面処理が
  必要な場合があります。
- 樹木: 既存植栽（ground-trees内）と森林追加分（forest）は重複回避済み
  （既存木から7m以内には植えていません）。公園パーツの園路にかかる森林106本は
  forestパーツ側で間引き済み（56,215→56,109本）。
- 屋根: 戸建て屋根は既存建物の箱の上に載せる別オブジェクトです。PLATEAU LOD1の
  高さは屋根頂部まで含むため、現状では総高さが実物より中央値約1.6m高くなります。
  壁を下げて合わせるかは判断待ち（建物パーツ側の修正が必要）。
- 欠落建物: ビニールハウスは畑パーツと重複するため除外済み。部分的に既存建物と
  重なる270件は二重防止のため未構築です。
- 交差点テンプレートは道路の南北両ファイルに含まれます（各ファイル単体で
  開けるようにするため）。main では南側のものだけリンクしています。

## 既知の未完了・推定箇所

- 推定配置: 配電柱14,268本、車、小物の一部、歩道橋の型・色・昇降方式の大半、
  橋の幅・高さ・橋脚位置、鉄塔の高さ・型（電圧級の典型値）、畑の種類分類、
  森林の樹種・配置、商業施設の駐車枠・入口まわり。
- 団地テクスチャ画像自体の統一（色調混在・背面ドア繰り返し等）は未実施。
  ねいろさんへ仕様を渡して作成依頼中。
- 京成本線の鉄道橋2か所、12m未満の小橋57件、変電所構内設備は未作成。
- 八千代台団地は14棟のみ詳細化（団地全体ではない）。
- 小さい道路の車道幅は未正規化。歩道追加区間の交差点部・衝突は未確認箇所あり。
- 周辺地面は地面画像＋起伏のみ（周辺都市の建物なし）。海面は市域基準より
  約24m下に見えます。
- 戸建て屋根の形状・テクスチャ種別の割り当ては推定（棟ごとの実物未照合）。
  共同住宅（用途412、4,110棟）と用途不明（461、9,208棟、小屋・車庫中心）には
  屋根を付けていません。欠落建物の高さはほぼ推定です。
- 公園の遊具・ベンチ・東屋・看板・花壇・墓石・資材の山の位置、園路が無い公園の
  周回路は推定。空き地の判定はOSMタグのみ。大規模16公園は既存整備との重複回避の
  ため看板・フェンスのみ追加しています。
- 速度路面文字の数字（50/40）は道路種別からの推定で、実制限速度と違う区間が
  ありえます。青看板の地名・向き、ゼブラ形状、カーブミラー・駐車禁止標識等の
  位置は推定です。
- 軽量化とVRChat描画距離の調整は四季さん担当。

## 出典

- 建物: 出典：国土交通省 Project PLATEAU『3D都市モデル（Project PLATEAU）八千代市（2022年度）』を加工して作成
- 航空写真・標高: 出典：国土地理院（地理院タイル）https://maps.gsi.go.jp/development/ichiran.html を加工して作成
- 道路・橋・鉄塔・水面・畑・森林等の位置データ: © OpenStreetMap contributors (ODbL)
- 建物・地面テクスチャ、小物、車、植栽モデル: おちゃさん制作
  （2026-12-22以降、テクスチャ・小物の分担はねいろさん）
- 屋根テクスチャ原画（瓦・スレート）: おちゃさん制作（色替え・金属屋根はもち制作）
- 水面テクスチャ、森林の簡易樹木、公園地面の一部、路面文字・標識テクスチャ: もち制作

## SHA-256（全桁）

- `yachiyo-detail11-main.blend`: `739efa6a3f0b379fdaadef89000d4f864710358703dd05aa29b879fdb06fcb1f`
- `yachiyo-detail11-bridges.blend`: `5fbf07a2d996ac32c3c7981a903a5dab871392238cf946e6673f900e50f8b365`
- `yachiyo-detail11-buildings-1.blend`: `89b63f9b7e230766995a407ef1972fcb3c68aea8725645466384089fe7910604`
- `yachiyo-detail11-buildings-2.blend`: `6b74a68f11d88008db2be4116da4d71d8bc039b6d60fcbff4bb9c86c35aea704`
- `yachiyo-detail11-buildings-3.blend`: `71b68d74964553ab18115c149d268dd7c7c8af6f284a6d5c075af001d00f7436`
- `yachiyo-detail11-buildings-overlays.blend`: `5e2236dec1d9027d4f6e8252dbe0dfa8700ed959f318d801596a463a9145f5c6`
- `yachiyo-detail11-commercial.blend`: `56906ff39174ad707577671290b57a1e7bffe1bbcba5c18f1f7020e771a856ac`
- `yachiyo-detail11-danchi-texture-fix-1.blend`: `a24c77cc0d9ba36409cb1a4693e8d720603c82f70ae8bc0c8e3b6472566b2450`
- `yachiyo-detail11-danchi-texture-fix-2.blend`: `bb0d5cf560bcf0f5135c5d2a8d498172e822cd3acdf79c0c0a667ab1ee6ce4bd`
- `yachiyo-detail11-danchi-texture-fix-3.blend`: `b6833dbe442a241ca8dfcb45ebdc839f1fc16aece232b780a76c5cc62276eea6`
- `yachiyo-detail11-fields.blend`: `ef84d689c5f3cb62406500f6f244bcc963ba8fa052f4c61e474a312768c9168b`
- `yachiyo-detail11-footbridges.blend`: `e1341071fcd9282f994af4d2c7a719f828d65d58722a5952e8792139cc218ce1`
- `yachiyo-detail11-forest.blend`: `ef3256c1ce931b536f7843c2be8b3b54e7e0e1944eed12f9f40cf0de99e997f8`
- `yachiyo-detail11-ground-aerial.blend`: `d310a40d9e3067e85ec7760d363b9278cd06e467b8f92c36b3ca3219c6ef5200`
- `yachiyo-detail11-ground-trees.blend`: `10a96f5562a3551bfa4205e53c61f4ae7d019844302416ef1b69db331835b4ad`
- `yachiyo-detail11-props.blend`: `c37914a77ff7c878dccb64d2659b7ac9e14e7ecb7cc2fd96cdcf5c45a4731054`
- `yachiyo-detail11-roads-north.blend`: `c214cd85d5512a205780b8583bf180cf0c46899ca0d0745a65755ef85a4f3ade`
- `yachiyo-detail11-roads-south.blend`: `162da2270f616b47c318e2d7f3bd3ed430cd30294d4a8d0ac5272066dcfcb158`
- `yachiyo-detail11-station-rail.blend`: `ca27db2283724f0f6ddaed84670ff01cccec096ecffe3d7b7c8acb50b0d91b00`
- `yachiyo-detail11-surroundings-terrain.blend`: `26f0c22f757d5f3a5c6c474e2a31ca20d86eeec4393214f7d8064e74addfd8d7`
- `yachiyo-detail11-towers.blend`: `c08e75bdf7a1fa1f54fd17af5b420d230ae9c6582363c325648c344000053b84`
- `yachiyo-detail11-water.blend`: `757ac67acb3bfdc8ad630ea190ebd54dfdcedffa23928fb39a23ec941894886e`
- `yachiyo-detail11-houses-roofs-1.blend`: `39d15a13f7ee8304f667d2d15955e32e8e1823fb5eb120930f3085baaacd973c`
- `yachiyo-detail11-houses-roofs-2.blend`: `7dcf0e835715bb5832f9e761603eacc55f8ea239149b12c8c80b7e91c0c88ba8`
- `yachiyo-detail11-houses-roofs-3.blend`: `b1b665c578a9c0afe37d0f6100cb1be59aa9820757291f7b4f2b1e28c8653f9d`
- `yachiyo-detail11-missing-buildings.blend`: `d8dc1bc076ae1ade75a0b5d48ee5be0e80ba5d58790515de37fc197e72dd7ffc`
- `yachiyo-detail11-parks.blend`: `41698fefd55613f34251589c45c9b90c0e323210efb91f227670536042da820a`
- `yachiyo-detail11-roadmarkings-stations.blend`: `6a586fadb22e1a6b7fdeb479e816933a6f053771b89903a7ddce105df99ff030`
