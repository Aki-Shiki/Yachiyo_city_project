# 八千代市モデル 軽量FBX版（エリア統合）

Unityで固まらないよう、FBX出力時だけ「エリア（1km区画）×カテゴリ」で統合した版です。
元のdetail14 .blendは統合せず保持しています（統合は出力用コピーのみ）。

## 内容
- `yachiyo-light-area01.fbx` 〜 `area21.fbx`: 表示用。エリアごとに `Area_X##_Y##`（Empty）の下に
  カテゴリ別統合オブジェクト（Buildings / Roads / Ground / Props / Parks / Station など）が入ります。
  建物と屋根（戸建て屋根・アパート屋根・屋上設備・団地屋根・欠落建物・オーバーレイ）は
  同じ `Buildings_X##_Y##` 1オブジェクトにセットで統合済みです。
- `yachiyo-light-outside.fbx`: 周辺地形＋富士山（Terrain / Fuji）。
- `yachiyo-light-colliders-areaNN.fbx`: 簡易コライダー用。建物の外形ボックス（AABB）を
  エリアごとに1オブジェクトへ統合した、表示用とは別FBXです（area01・21は建物なしのため無し）。
  Unityでは MeshCollider（Convex OFF）を付け、表示用とは別レイヤー推奨。地面は表示用の
  Groundオブジェクトにコライダーを付ける想定です。
- `Textures/`: テクスチャ838枚（約40MB）。FBX内の参照はすべて相対パス `Textures/<画像名>` に
  書き換え済みで、参照832件すべてが同梱ファイルに存在することを確認済みです。
- `instances/`: Geometry Nodes分（森林・植栽・小物GN・道路GN・オーバーレイGN）の
  テンプレートFBX＋配置CSV＋`YachiyoInstanceImporter.cs`。表示用FBXには含まれていないので、
  必要な場合はImporterで配置してください。
- `yachiyo-light-merged.blend`: 統合済み中間ファイル（再出力用）。`manifest.json`: エリア別内訳。
- `work/`: 統合スクリプトと中間ファイル（Unityには不要）。

## 実測（before / after）
- オブジェクト数: 約183,387 → 表示用1,412（＋エリアEmpty227）＋コライダー73。
  FBX再インポート実測では全41ファイル合計1,788オブジェクト（メッシュ1,487）。
- ポリゴン数: 表示用 約684万（＋周辺地形・富士山 約31万）。小物（車・電柱など）と
  公園・駅・鉄塔などはdecimate／簡易形状化済み（電柱は簡易形状に置換、文字は低解像度化）。
- ファイルサイズ: 表示用21ファイル合計約294MB、最大17.0MB（全ファイル25MiB未満）。
  コライダー合計約10MB。テクスチャ約40MB。
- 区画は建物73区画に加え、道路・地面などの周辺範囲を含め227エリアあります。

## Unity手順
1. このフォルダのFBXと `Textures/` を同じ階層で `Assets/` 配下に入れてください
   （FBXとTexturesが同じフォルダにあることが必須です）。
2. まず `yachiyo-light-area04.fbx` など1ファイルだけ入れて動作確認してから、残りを入れるのがおすすめです。
3. テクスチャの Filter Mode は Point (no filter) にしてください（ドット調再現）。
4. マテリアルが付かない場合はFBX Inspectorの Materials → Location を
   「Use External Materials (Legacy)」にしてReimportしてください。
5. エリア単位で表示/非表示・LOD・描画距離を調整できます（`Area_X##_Y##` 単位）。
   富士山は約130km先なので far plane / 描画距離に注意してください。
6. コライダーは `yachiyo-light-colliders-areaNN.fbx` を別途入れ、MeshRendererを切って
   MeshColliderだけ使う想定です。外形ボックスなので回転した建物では少し大きめになります。

## 検証済み / 未検証
- 全41 FBXをBlenderで再インポートし、オブジェクト数・マテリアル・テクスチャ参照を確認済み。
  FBX内に絶対パス（/home/...）は残っていません。
- 代表区画 X03_Y01 をレンダリング確認済み
  （`yachiyo-light-district-X03_Y01.png` / `-closeup.png`）。
- Unity実機での取り込み確認は未実施です。ポリゴン総数は約715万あるため、
  PCによってはエリア単位の表示切替やLODが引き続き必要になる場合があります。
- decimate／簡易形状化した小物・公園・鉄塔などは、元の形状から簡略化されています。

出典: PLATEAU（国土交通省）、国土地理院、© OpenStreetMap contributors。
テクスチャ制作: おちゃさん・ねいろさん。
