# detail13 FBX 更新分（2026-12-23）

ねいろさん団地テクスチャ（正面/背面修正版）を一般アパートへ展開し、
影響パーツをFBX再出力した更新分です。既存の `model/detail13-fbx/` の
同名ファイルを置き換える想定です（river-props-lod は新規追加）。

## 対象

- 一般アパート 2,098棟（buildings-1: 709 / buildings-2: 778 / buildings-3: 611）
  - 高さ 8.0〜14.93m（3〜5階級）。UVは1タイル=3m（1階）で、
    ねいろさんテクスチャの階高と一致するため対象外は0棟。
  - 2階建て級の低層アパートはこのマテリアル（Wall_apt_front/back）を
    使っていないため含まれません。
- Mapping倍率（0.25, 1.0）維持、補間はニアレスト（Closest）。
- 団地33棟・水面512版・河川敷テクスチャ・小物板ポリLODも含みます。

## ファイル（27点、合計約267MiB、全ファイル25MiB未満）

- buildings-1 part01〜08、buildings-2 part01〜07、buildings-3 part01〜05（20点）
- buildings-overlays.fbx / buildings-overlays-templates.fbx /
  buildings-overlays-instances.csv（配置CSVは従来どおり）
- water.fbx、riverbanks.fbx
- river-props-lod.fbx（新規）/ river-props-lod-placements.csv（113件）

各ファイルのオブジェクト数・バイト数は update-stats.json 参照
（templates は再出力後 140,460B、4オブジェクト）。

## 検証

- 代表FBXを再インポートし、オブジェクト数・区画Empty階層・代表棟の
  位置/寸法/親フォルダが元と一致することを確認。
- 代表アパート（3階級・5階級）の前後レンダリングで階の窓列が
  ずれないことを確認。

Unity側ではテクスチャの Filter Mode を Point (no filter) にしてください。

出典: 国土交通省 Project PLATEAU『3D都市モデル（Project PLATEAU）八千代市（2022年度）』を加工して作成／© OpenStreetMap contributors (ODbL)。テクスチャ制作: ねいろさん。
