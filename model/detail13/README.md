# 八千代市 3D都市モデル detail13（分割パーツ一式）

Blender 4.0.2 で作成。VRChat / Unity への取り込みを想定し、カテゴリ・1km区画ごとに
フォルダ（コレクション）分けしてあります。オブジェクトは統合していません。
detail12一式に、実在店舗・実在学校・東葉勝田台駅地下・地面区画分割・
山の高さ2.0倍・富士山を組み込んだ版です。市内起伏は入れず平坦のままです
（試作区画のみで組み込んでいません）。

## 開き方

1. 全ファイルを同じフォルダに置く。
2. `yachiyo-detail13-main.blend` を開く。全33パーツが相対パス（`//`）でリンクされて
   います（リンク含む176,719オブジェクト、2,022コレクション）。開くのに10分以上
   かかる場合があります。**建物と屋根（戸建て・アパート）の区画フォルダ222個は、
   初期状態でビューレイヤーから除外されています**（全区画を一度に評価すると
   メモリ不足になるため）。アウトライナーで必要な区画フォルダの除外チェックを
   外すと表示されます。Unityへは区画フォルダ単位で取り込む想定です。
   区画ごとの軽量化とLOD設定は四季さん担当です。
3. 個別パーツだけ開いて編集もできます。main はリンク参照なので、パーツ側の編集が
   main に反映されます。パーツのファイル名は変えないでください。
4. 参考用ファイル（`danchi-texture-fix-*`、`flatroof-colors`、割り当て表）は
   main にリンクしていません（二重表示防止）。

座標系: 原点 緯度35.722 / 経度140.100、x=東・y=北・単位メートル。
区画フォルダは原点(-4000,-4000)の1kmグリッドで、カテゴリ間で番号が対応します。
新規パーツの区画別組み込み状況は `yachiyo-detail13-district-checklist.md` を参照。

## ファイル一覧

| ファイル | バイト | MiB | オブジェクト数 | 内容 | SHA-256（先頭16桁） |
|---|---:|---:|---:|---|---|
| `yachiyo-detail13-apartment-roofs.blend` | 2,486,483 | 2.37 | 2,502 | 低層アパート勾配屋根2,500棟（陸屋根判定721棟は除外済みv2） | `68ed9ed48654cb40…` |
| `yachiyo-detail13-bridges.blend` | 574,763 | 0.55 | 968 | 道路橋70橋＋橋名板 | `5fbf07a2d996ac32…` |
| `yachiyo-detail13-buildings-1.blend` | 14,503,237 | 13.83 | 25,074 | 建物（南18区画、団地UV修正＋陸屋根色適用済み） | `dde449110fa4a7dc…` |
| `yachiyo-detail13-buildings-2.blend` | 14,172,189 | 13.52 | 24,122 | 建物（中央12区画、団地UV修正＋陸屋根色適用済み） | `e99e0be226690e54…` |
| `yachiyo-detail13-buildings-3.blend` | 12,075,126 | 11.52 | 20,979 | 建物（北43区画、団地UV修正＋陸屋根色適用済み） | `869fd14df56d0f09…` |
| `yachiyo-detail13-buildings-overlays.blend` | 6,371,263 | 6.08 | 21 | 建物オーバーレイ（ロビー帯・団地小物等） | `5e2236dec1d9027d…` |
| `yachiyo-detail13-commercial.blend` | 693,400 | 0.66 | 474 | 商業施設の駐車場・入口まわり（無地ポールサイン62基を削除し実在店舗パーツ優先） | `1bace5cf59d33137…` |
| `yachiyo-detail13-danchi-rooftop.blend` | 112,962 | 0.11 | 68 | 米本団地24棟の浅い切妻＋村上団地43棟の階段室ボックス | `82c38c05f5d7d930…` |
| `yachiyo-detail13-danchi-texture-fix-1.blend` | 375,552 | 0.36 | 46 | 団地UV修正の差し替え元46棟（適用済み、参考用・main未リンク） | `a24c77cc0d9ba364…` |
| `yachiyo-detail13-danchi-texture-fix-2.blend` | 284,072 | 0.27 | 39 | 団地UV修正の差し替え元39棟（適用済み、参考用・main未リンク） | `bb0d5cf560bcf0f5…` |
| `yachiyo-detail13-danchi-texture-fix-3.blend` | 272,875 | 0.26 | 47 | 団地UV修正の差し替え元47棟（適用済み、参考用・main未リンク） | `b6833dbe442a241c…` |
| `yachiyo-detail13-fields.blend` | 3,770,117 | 3.60 | 2,756 | 畑・田んぼ・果樹園＋ビニールハウス | `ef84d689c5f3cb62…` |
| `yachiyo-detail13-flatroof-assignment.csv` | 275,172 | 0.26 | - |  | `802c9046c520aafa…` |
| `yachiyo-detail13-flatroof-assignment.json` | 663,116 | 0.63 | - |  | `9a393053537ea251…` |
| `yachiyo-detail13-flatroof-colors.blend` | 201,219 | 0.19 | 7 | 陸屋根ドット調テクスチャ6種の材料・サンプル（建物へ適用済み、参考用・main未リンク） | `592b3518175dcdcc…` |
| `yachiyo-detail13-footbridges.blend` | 814,572 | 0.78 | 261 | 歩道橋24橋（種類分け）＋追加歩道約17km | `e1341071fcd9282f…` |
| `yachiyo-detail13-forest.blend` | 1,445,151 | 1.38 | 418 | 森林への追加植樹56,109本（区画フォルダ129） | `ef3256c1ce931b53…` |
| `yachiyo-detail13-fuji.blend` | 1,224,149 | 1.17 | 5 | 富士山扇形地形（西南西約130km、半径3帯、雪冠色分け、2.0倍誇張） | `77bba6c288dfd2a0…` |
| `yachiyo-detail13-ground-trees.blend` | 5,950,292 | 5.67 | 54 | 既存植栽・団地公園・新川護岸・テンプレート（土地利用地面は地面パーツへ移行） | `7d8fd39befc0c107…` |
| `yachiyo-detail13-ground.blend` | 22,754,569 | 21.70 | 634 | 地面73区画分割（航空写真・土地利用・駐車場面、区画フォルダ73＋区画外、東葉勝田台出入口開口6か所） | `e20e6e36c3b7426f…` |
| `yachiyo-detail13-houses-roofs-1.blend` | 11,406,056 | 10.88 | 15,385 | 戸建て勾配屋根15,383棟（南・中央寄り） | `39d15a13f7ee8304…` |
| `yachiyo-detail13-houses-roofs-2.blend` | 12,017,041 | 11.46 | 15,385 | 戸建て勾配屋根15,383棟（中央） | `7dcf0e835715bb58…` |
| `yachiyo-detail13-houses-roofs-3.blend` | 11,940,633 | 11.39 | 15,383 | 戸建て勾配屋根15,381棟（北） | `b1b665c578a9c0af…` |
| `yachiyo-detail13-main-district.png` | 2,010,681 | 1.92 | - | 代表区画画像（東葉勝田台駅周辺X06_Y03、地下出入口・道路開口） | `9f5dd7e10f966cff…` |
| `yachiyo-detail13-main.blend` | 2,478,435 | 2.36 | 176,719（リンク含む） | メインファイル。全33パーツを相対パスでリンク。まずこれを開く（建物・屋根区画222フォルダは初期除外） | `bc883cbf16ee2e7a…` |
| `yachiyo-detail13-missing-buildings.blend` | 1,169,634 | 1.12 | 452 | マップにあるがモデルに無かった建物450棟 | `d8dc1bc076ae1ade…` |
| `yachiyo-detail13-parks.blend` | 18,372,566 | 17.52 | 2,590 | 公園・遊び場・球技場・墓地・空き地（旧校庭面78オブジェクトを削除し学校パーツへ置き換え） | `55d11b3e5ad3b88e…` |
| `yachiyo-detail13-props.blend` | 17,426,573 | 16.62 | 32,904 | 小物・車・配電柱（推定配置）等 | `c37914a77ff7c878…` |
| `yachiyo-detail13-real-shops.blend` | 3,710,396 | 3.54 | 2,866 | 実在店舗580店（コンビニ59・ファミレス6・スーパー21・ドラッグ32等、看板・店先・ポール看板269基、41区画） | `7ae747680038f0d6…` |
| `yachiyo-detail13-riverbanks.blend` | 601,217 | 0.57 | 1,999 | 河川敷・堤防・天端遊歩道・桜並木補植1,434本・水門（区画フォルダ36） | `a1119dfc8643fcc0…` |
| `yachiyo-detail13-roadmarkings-stations.blend` | 1,196,654 | 1.14 | 2,729 | ゼブラ・路面文字・青看板・カーブミラー・駅前標識等 | `6a586fadb22e1a6b…` |
| `yachiyo-detail13-roads-north.blend` | 19,603,472 | 18.70 | 972 | 道路（北半分、区画フォルダ104） | `5c7a033e9df1971e…` |
| `yachiyo-detail13-roads-south.blend` | 22,496,485 | 21.45 | 1,117 | 道路（南半分、区画フォルダ101、X06_Y03で地下出入口開口6か所を切断） | `9b9038e31d346a26…` |
| `yachiyo-detail13-rooftop-equipment.blend` | 1,248,591 | 1.19 | 1,993 | 屋上設備1,991点（避雷針239・水槽208・アンテナ・塔屋・室外機・太陽光、55区画） | `13d0c4810b744e41…` |
| `yachiyo-detail13-schools.blend` | 1,697,041 | 1.62 | 1,318 | 実在学校45校（校庭・トラック38校・プール・校門・校名板、24区画） | `473c4e2d3f94fbc5…` |
| `yachiyo-detail13-shops-schools.png` | 2,069,843 | 1.97 | - | 代表区画画像（八千代台周辺X03_Y01、お店・学校校庭） | `2e0aa894907d4458…` |
| `yachiyo-detail13-station-platforms.blend` | 478,935 | 0.46 | 1,734 | 駅ホーム7駅分（駅ごとに形式・屋根・設備を分けて構築） | `c84417f74c5124e0…` |
| `yachiyo-detail13-station-rail.blend` | 16,856,337 | 16.08 | 25 | 駅・線路・架線柱等（旧ホーム521面を削除し新ホームへ置き換え） | `cf50dc1fe6004da8…` |
| `yachiyo-detail13-surroundings-terrain.blend` | 11,521,152 | 10.99 | 99 | 周辺地面（±17km＋±60km、DEM起伏、遠方山2.0倍誇張v2） | `01c8ea5e7c1adbc7…` |
| `yachiyo-detail13-towers.blend` | 1,388,498 | 1.32 | 643 | 送電鉄塔328基＋送電線313区間 | `c08e75bdf7a1fa1f…` |
| `yachiyo-detail13-underground.blend` | 4,986,944 | 4.76 | 736 | 東葉勝田台駅地下（B1コンコース・改札・連絡通路・地上出入口6か所・トンネル延長、X06_Y03） | `8198b38dc34440be…` |
| `yachiyo-detail13-water.blend` | 506,622 | 0.48 | 105 | 川・池の水面103面 | `757ac67acb3bfdc8…` |

その他: 陸屋根色割り当て表（json/csv）、区画別チェック表、代表区画画像、本README。
全ファイル25MiB未満（GitHubブラウザアップロード上限）です。一式合計 254,204,085 バイト
（約242MiB、README・チェック表含む）。

## フォルダ構成（main内）

- `Buildings` > 区画フォルダ73（建物69,813棟＋微小成分362、初期除外）
- `Houses_Roofs` > 区画フォルダ（戸建て屋根46,147棟＋アパート屋根2,500棟、初期除外）
- `Roads` > 区画フォルダ205＋交差点テンプレート
- `Ground` > 区画フォルダ73＋`Ground_Outside_Districts`＋`Entrance_Holes`
  （地面はコライダー用に区画分割済み。原点は区画中心）
- `RealShops` > 区画フォルダ41 > 店舗フォルダ580
- `Schools` > 区画フォルダ24 > 学校フォルダ45
- `東葉勝田台駅_地下` > `X06_Y03` > コンコース_B1／改札・設備／出入口_地上／
  連絡通路／トンネル延長／階段・エスカレーター接続
- `Fuji_Sector`（富士山、半径3帯。描画距離カリング用）
- `Rooftop_Equipment` > 区画フォルダ55、`Danchi_Rooftop`、`Riverbanks` > 区画36
- `Station_Platforms` > 駅別フォルダ7、`Station_Landmark` / `Station_Rail_Fix`
- `Pedestrian_Bridges` / `Sidewalks_Added`、`Bridges`、`Water`、
  `Transmission_Towers`、`Fields`、`Forest`、`Detail12_Commercial`
- `Missing_Buildings`、`Parks` / `Vacant_Lots` / `Cemeteries_Shrines` /
  `Grass_Areas`、`RoadMarkings_Stations`
- 周辺地形・既存植栽・小物・テンプレート類（削除しないでください）

## detail13での重複・置き換え関係

- 実在店舗: detail12商業パーツの無地ポールサイン62基を削除し、本パーツの
  店名入りポール看板269基を優先。駐車場・入口まわりは商業パーツに残置。
  看板は店名文字＋ブランド色帯のみで、ロゴ画像は使っていません。
- 学校: 公園パーツの旧校庭面（Schoolyards、78オブジェクト・47コレクション）を
  削除し、学校パーツの校庭・トラック・プールへ置き換え。
- 地下出入口: 地面パーツ（X06_Y03）と道路パーツ（roads-south、X06_Y03）の
  両方に、確定座標・7.2×3.6m・角度付きで開口6か所（T1/T2/T3/A3/A1/A2）を
  切り抜き済み。地面の除去面積は航空写真層で155.52m²（6×25.92m²）、
  道路側はアスファルト等81.53m²。階段が地上からコンコース床まで続きます。
- 地面: 旧ground-aerial（航空写真地面）と旧ground-treesの土地利用地面を、
  73区画分割した地面パーツへ置き換え。既存植栽・団地公園・護岸・
  テンプレートはground-treesパーツに残置（Yachiyo_Treesも移設）。
  周辺地形の市内部分はz=-0.5mで地面の下にあります。
- 周辺地形: 山を距離段階式で遠方2.0倍に誇張したv2へ差し替え
  （筑波山は約1,624m表示）。富士山は別パーツで追加（約130km先、
  見かけ仰角約3.2°）。どちらも見栄え優先で実寸ではありません。
- detail12までの置き換え（アパート屋根v2・陸屋根色・屋上設備・駅ホーム・
  河川敷・鉄塔・水面・畑田・団地UV・橋・樹木）はそのまま維持。

## 既知の未完了・推定箇所

- 屋根総高さ: PLATEAU高さは屋根頂部含みのため、戸建ては中央値約1.6m、
  アパートは約1.8m高くなっています。壁を下げるかは四季さん判断待ち。
- 団地テクスチャ統一: ねいろさんの試作確認済み、正面・背面ドア版の修正待ち。
  テラス背面・妻側と団地ごとの色違いは未着。
- 小さい道路の車道幅は未正規化。市内起伏は四季さん判断で入れていません。
- 店舗の営業状態はOpenStreetMap取得時点の情報で、閉店・移転・未登録が
  あり得ます（ファミレスは6店舗のみ確認）。看板の形・位置は推定。
- 学校のトラック位置・校門位置・推定プール位置は推定。みどりが丘第二小は
  地図データに敷地が無く公開情報からの推定矩形。幼稚園・保育園は5園のみ。
- 地下コンコース寸法・通路経路・A1/A2位置は推定。京成側コンコース内部と
  T3地下駐輪場内部は未作成。
- 富士山・筑波山は描画距離（富士山約130km、筑波山約56km）とフォグの
  調整が必要です。軽量化・LOD・描画距離は四季さん担当。
- 陸屋根判定・屋上設備配置・屋根色、堤防断面・桜/ベンチ配置、駅ホームの
  屋根範囲・階段/ベンチ位置は推定。パラペット未追加。
  主要6河川以外の支流17河川の河川敷は未実施。
- 京成本線の鉄道橋2か所、12m未満の小橋57件、変電所構内設備は未作成。
  八千代台団地は14棟のみ詳細化。
- 推定配置: 配電柱、車、小物の一部、歩道橋の型・色、橋・鉄塔の寸法、
  畑の分類、森林の樹種・配置、公園遊具等の位置、速度路面文字の数字。

## 出典

- 建物: 出典：国土交通省 Project PLATEAU『3D都市モデル（Project PLATEAU）八千代市（2022年度）』を加工して作成
- 航空写真・標高: 出典：国土地理院（地理院タイル）https://maps.gsi.go.jp/development/ichiran.html を加工して作成
- 道路・橋・鉄塔・水面・畑・森林・河川・駅・店舗・学校位置等のデータ: © OpenStreetMap contributors (ODbL)
- 建物・地面テクスチャ、小物、車、植栽モデル、屋根テクスチャ原画: おちゃさん制作
  （2026-12-22以降、テクスチャ・小物の分担はねいろさん。団地・水面テクスチャ試作はねいろさん制作、確認中）
- 屋根色替え・金属屋根・陸屋根テクスチャ・水面テクスチャ・河川敷テクスチャ・
  駅ホーム・地下・店舗看板・校名板: もち制作

## SHA-256（全桁）

- `yachiyo-detail13-apartment-roofs.blend`: `68ed9ed48654cb40c96c4215af7d8a8866a771a544d7fc1c97a5de179f2bd591`
- `yachiyo-detail13-bridges.blend`: `5fbf07a2d996ac32c3c7981a903a5dab871392238cf946e6673f900e50f8b365`
- `yachiyo-detail13-buildings-1.blend`: `dde449110fa4a7dc4dd41f0b8eb5040326352a5cf3afce4762285f1728dee7e5`
- `yachiyo-detail13-buildings-2.blend`: `e99e0be226690e54063ad1d05d8abb4e8a5c13f8354aecd8dd55f61caa1e1877`
- `yachiyo-detail13-buildings-3.blend`: `869fd14df56d0f09e0eaab75ea607ce8628ca52e7ffabc8fe42771817ff4d5f5`
- `yachiyo-detail13-buildings-overlays.blend`: `5e2236dec1d9027d4f6e8252dbe0dfa8700ed959f318d801596a463a9145f5c6`
- `yachiyo-detail13-commercial.blend`: `1bace5cf59d3313742e26ef60053583483467218f30f4fb5afaacc27e409cb6f`
- `yachiyo-detail13-danchi-rooftop.blend`: `82c38c05f5d7d9303bff0289ae47b3fe5a6ecfa59edb2690e7ab10c2ae38ac6b`
- `yachiyo-detail13-danchi-texture-fix-1.blend`: `a24c77cc0d9ba36409cb1a4693e8d720603c82f70ae8bc0c8e3b6472566b2450`
- `yachiyo-detail13-danchi-texture-fix-2.blend`: `bb0d5cf560bcf0f5135c5d2a8d498172e822cd3acdf79c0c0a667ab1ee6ce4bd`
- `yachiyo-detail13-danchi-texture-fix-3.blend`: `b6833dbe442a241ca8dfcb45ebdc839f1fc16aece232b780a76c5cc62276eea6`
- `yachiyo-detail13-fields.blend`: `ef84d689c5f3cb62406500f6f244bcc963ba8fa052f4c61e474a312768c9168b`
- `yachiyo-detail13-flatroof-colors.blend`: `592b3518175dcdcc304414280cc3705a6f3526cc6367cdd679ba20c80bff599f`
- `yachiyo-detail13-footbridges.blend`: `e1341071fcd9282f994af4d2c7a719f828d65d58722a5952e8792139cc218ce1`
- `yachiyo-detail13-forest.blend`: `ef3256c1ce931b536f7843c2be8b3b54e7e0e1944eed12f9f40cf0de99e997f8`
- `yachiyo-detail13-fuji.blend`: `77bba6c288dfd2a0408c0033b4cba48f5ce87dc048fa7ad8e068a77439324d62`
- `yachiyo-detail13-ground-trees.blend`: `7d8fd39befc0c107ecfe51444c617ead06aad35d817e7488085f84601be47052`
- `yachiyo-detail13-ground.blend`: `e20e6e36c3b7426fd88e91296e2b93fcc87d39f5c2b619763c2c5467f052f778`
- `yachiyo-detail13-houses-roofs-1.blend`: `39d15a13f7ee8304f667d2d15955e32e8e1823fb5eb120930f3085baaacd973c`
- `yachiyo-detail13-houses-roofs-2.blend`: `7dcf0e835715bb5832f9e761603eacc55f8ea239149b12c8c80b7e91c0c88ba8`
- `yachiyo-detail13-houses-roofs-3.blend`: `b1b665c578a9c0afe37d0f6100cb1be59aa9820757291f7b4f2b1e28c8653f9d`
- `yachiyo-detail13-main.blend`: `bc883cbf16ee2e7ab8d3afe88da8310fdd392f00393a1524448eea91fe499510`
- `yachiyo-detail13-missing-buildings.blend`: `d8dc1bc076ae1ade75a0b5d48ee5be0e80ba5d58790515de37fc197e72dd7ffc`
- `yachiyo-detail13-parks.blend`: `55d11b3e5ad3b88e6cc7fe90dbbbce300ecc04d7875566a90a8574f695d111b7`
- `yachiyo-detail13-props.blend`: `c37914a77ff7c878dccb64d2659b7ac9e14e7ecb7cc2fd96cdcf5c45a4731054`
- `yachiyo-detail13-real-shops.blend`: `7ae747680038f0d67a1f65b1a2356dbe997d7c13b7079128140a10de48ed4b8a`
- `yachiyo-detail13-riverbanks.blend`: `a1119dfc8643fcc0908075f0009f93781953dcd952809d8b66c157b6e961a79b`
- `yachiyo-detail13-roadmarkings-stations.blend`: `6a586fadb22e1a6b7fdeb479e816933a6f053771b89903a7ddce105df99ff030`
- `yachiyo-detail13-roads-north.blend`: `5c7a033e9df1971eaca3a88a20b04ee4c76bf24965ca1f291bfb7366314eecf1`
- `yachiyo-detail13-roads-south.blend`: `9b9038e31d346a266c60d18fa1008e701232ad383462971d378a58fe011045e4`
- `yachiyo-detail13-rooftop-equipment.blend`: `13d0c4810b744e4147e333fb1a5b9b322aecd4f5e58820d231199ea90e5201dd`
- `yachiyo-detail13-schools.blend`: `473c4e2d3f94fbc5c4bc9618835e73b349d48b47bda8a950fc60bc21e112b3f1`
- `yachiyo-detail13-station-platforms.blend`: `c84417f74c5124e0b0e258ddf903d586e2f84a1029f43063ce5e941ed416911f`
- `yachiyo-detail13-station-rail.blend`: `cf50dc1fe6004da8c200f4b7dd65477d2995642630585b226a90216dbb41f926`
- `yachiyo-detail13-surroundings-terrain.blend`: `01c8ea5e7c1adbc707adb6bf0483bb61ab1bd0718bb4fe908d6906df64db9629`
- `yachiyo-detail13-towers.blend`: `c08e75bdf7a1fa1f54fd17af5b420d230ae9c6582363c325648c344000053b84`
- `yachiyo-detail13-underground.blend`: `8198b38dc34440be66d9a9cc0c98d0297e0fae04644bb9e2bcb04b4c76fee9ae`
- `yachiyo-detail13-water.blend`: `757ac67acb3bfdc8ad630ea190ebd54dfdcedffa23928fb39a23ec941894886e`
