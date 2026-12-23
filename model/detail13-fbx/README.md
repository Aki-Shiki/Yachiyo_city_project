# 八千代市 3D都市モデル detail13 FBX版（Unity取り込み用）

detail13分割パーツ一式（33パーツ）をFBX化したものです。Blender 4.0.2で出力。
屋根パーツ（戸建て屋根1/2/3・アパート屋根・欠落建物・団地屋上・学校）は、
妻側開口を修正した修正版 `yachiyo-roofs-fixed-*.blend` から出力しています
（出力FBX名はdetail13命名のまま）。

ファイル数: FBX 69点＋配置CSV 6点、合計 692.8 MiB。全ファイル25MiB未満です。

## Unity取り込み手順

1. FBXをUnityプロジェクトへ入れる。Import Settingsは基本デフォルトでよいです
   （Scale Factor 1、メートル単位、Y-up/-Z forwardで出力済み）。
2. テクスチャはFBXに埋め込み済みです。Unity側で抽出されたテクスチャの
   Filter Mode を **Point (no filter)** にすると、ドット調テクスチャが
   Blenderのニアレスト表示どおりに再現されます（FBXはフィルタ設定を持てません）。
   航空写真地面など写真系は Bilinear のままでよいです。
3. コレクション（区画フォルダ）はEmptyのノード階層として再現しています。
   区画フォルダ単位でGameObjectを有効/無効・LODグループ化できます。
   オブジェクトは統合せず1個ずつ保持し、原点・位置は元のままです。
4. 大きいパーツは区画・カテゴリで分割しています（下表）。建物は区画フォルダを
   数区画ずつまとめた part01〜、戸建て屋根も同様、小物はカテゴリ別、
   電柱は1kmグリッドのY帯別、公園は Parks / rest の2分割です。
   全部を同じ原点に置けば元の街並みに重なります。
5. コライダーは地面（ground）の区画フォルダ単位でMeshColliderを付ける想定です。
   建物・道路も区画フォルダごとに付けられます。

## Geometry Nodesインスタンス（森林・既存植栽・小物等）

FBXはインスタンス配置を持てないため、実体化すると森林だけで約840万ポリゴン級に
なるものは、**テンプレートFBX＋配置CSV** に分けています。

| パーツ | インスタンス数 | テンプレート |
|---|---:|---|
| forest | 56,109 | Template_Forest_* 4種 |
| ground-trees | 44,420 | Template_Tree_* / Template_Ocha_* / Template_Danchi_* |
| props-gn | 21,292 | Template_PropsV3_* |
| roads-south | 5,681 | Template_Intersection_* |
| roads-north | 3,732 | Template_Intersection_* |
| buildings-overlays | 114 | Template_Danchi_* / Template_Yachiyodai_* |

CSV列: parent_object, collection_path, template, pos_x/y/z, rot_x/y/z_deg, scale_x/y/z
（Blender座標 x=東・y=北・z=上、メートル）。Unity座標への変換は
位置 (x, z, y)、Y回転 = -rot_z が目安です。同梱の `YachiyoInstanceImporter.cs` が
テンプレートPrefabをCSVどおりに配置するサンプルです（最初に1本置いて向きを確認してください）。
GPUインスタンシングやLODは区画フォルダ（collection_path）単位で組めます。

## FBX化で失われる・変わるもの

- Geometry Nodesの配置は上記CSV方式になります（FBX単体では樹木・点字ブロック等が出ません）。
- カスタム属性は頂点カラー以外失われます。建物の RoofColor は頂点カラーとして保持済み
  （Unity標準シェーダーは頂点カラーをそのまま表示しないため、使う場合は対応シェーダーが必要です）。
  富士山の雪冠色分け（Col）も頂点カラーです。
- マテリアルはPrincipledの基本色・テクスチャ・粗さ程度に簡略化されます。
  手続きテクスチャや発光の細部はUnity側で調整してください。
- 文字オブジェクト（駅名標・校名板等）はメッシュ化済みです（曲線解像度を下げているため、
  拡大すると文字の輪郭がやや粗くなります）。
- テンプレート用オブジェクト、Sun/Camera/ライトは除外しています。
- main.blendのリンク構造・ビューレイヤー除外フォルダはFBXにはありません（全区画入りです）。
- 参考用ファイル（danchi-texture-fix、flatroof-colors、割り当て表）はFBX化していません。

## ファイル一覧

| ファイル | MiB | オブジェクト数 |
|---|---:|---:|
| `yachiyo-detail13-apartment-roofs.fbx` | 9.55 | 2,500 |
| `yachiyo-detail13-bridges.fbx` | 3.47 | 966 |
| `yachiyo-detail13-buildings-1-part01.fbx` | 14.52 | 4,006 |
| `yachiyo-detail13-buildings-1-part02.fbx` | 11.21 | 3,019 |
| `yachiyo-detail13-buildings-1-part03.fbx` | 15.23 | 4,184 |
| `yachiyo-detail13-buildings-1-part04.fbx` | 11.47 | 3,082 |
| `yachiyo-detail13-buildings-1-part05.fbx` | 11.45 | 3,093 |
| `yachiyo-detail13-buildings-1-part06.fbx` | 13.63 | 3,775 |
| `yachiyo-detail13-buildings-1-part07.fbx` | 13.74 | 3,700 |
| `yachiyo-detail13-buildings-1-part08.fbx` | 1.03 | 215 |
| `yachiyo-detail13-buildings-2-part01.fbx` | 13.28 | 3,627 |
| `yachiyo-detail13-buildings-2-part02.fbx` | 12.34 | 3,319 |
| `yachiyo-detail13-buildings-2-part03.fbx` | 12.01 | 3,246 |
| `yachiyo-detail13-buildings-2-part04.fbx` | 15.66 | 4,358 |
| `yachiyo-detail13-buildings-2-part05.fbx` | 13.45 | 3,674 |
| `yachiyo-detail13-buildings-2-part06.fbx` | 13.46 | 3,646 |
| `yachiyo-detail13-buildings-2-part07.fbx` | 8.45 | 2,252 |
| `yachiyo-detail13-buildings-3-part01.fbx` | 13.29 | 3,610 |
| `yachiyo-detail13-buildings-3-part02.fbx` | 15.34 | 4,199 |
| `yachiyo-detail13-buildings-3-part03.fbx` | 18.88 | 5,234 |
| `yachiyo-detail13-buildings-3-part04.fbx` | 18.34 | 5,053 |
| `yachiyo-detail13-buildings-3-part05.fbx` | 10.65 | 2,883 |
| `yachiyo-detail13-buildings-overlays-instances.csv` | 0.01 | 114配置 |
| `yachiyo-detail13-buildings-overlays-templates.fbx` | 0.13 | - |
| `yachiyo-detail13-buildings-overlays.fbx` | 5.50 | 7 |
| `yachiyo-detail13-commercial.fbx` | 1.21 | 469 |
| `yachiyo-detail13-danchi-rooftop.fbx` | 0.20 | 67 |
| `yachiyo-detail13-fields.fbx` | 9.80 | 2,754 |
| `yachiyo-detail13-footbridges.fbx` | 1.70 | 259 |
| `yachiyo-detail13-forest-instances.csv` | 6.58 | 56,109配置 |
| `yachiyo-detail13-forest-templates.fbx` | 0.04 | - |
| `yachiyo-detail13-fuji.fbx` | 1.55 | 3 |
| `yachiyo-detail13-ground-trees-instances.csv` | 4.90 | 44,420配置 |
| `yachiyo-detail13-ground-trees-templates.fbx` | 0.54 | - |
| `yachiyo-detail13-ground-trees.fbx` | 2.05 | 6 |
| `yachiyo-detail13-ground.fbx` | 21.84 | 632 |
| `yachiyo-detail13-houses-roofs-1-part01.fbx` | 19.12 | 5,243 |
| `yachiyo-detail13-houses-roofs-1-part02.fbx` | 19.50 | 5,399 |
| `yachiyo-detail13-houses-roofs-1-part03.fbx` | 17.33 | 4,741 |
| `yachiyo-detail13-houses-roofs-2-part01.fbx` | 21.02 | 5,751 |
| `yachiyo-detail13-houses-roofs-2-part02.fbx` | 18.04 | 4,912 |
| `yachiyo-detail13-houses-roofs-2-part03.fbx` | 17.52 | 4,720 |
| `yachiyo-detail13-houses-roofs-3-part01.fbx` | 18.76 | 5,092 |
| `yachiyo-detail13-houses-roofs-3-part02.fbx` | 17.76 | 4,827 |
| `yachiyo-detail13-houses-roofs-3-part03.fbx` | 20.16 | 5,462 |
| `yachiyo-detail13-missing-buildings.fbx` | 2.54 | 450 |
| `yachiyo-detail13-parks-Parks.fbx` | 17.63 | 1,919 |
| `yachiyo-detail13-parks-rest.fbx` | 10.44 | 669 |
| `yachiyo-detail13-props-cars.fbx` | 10.55 | 7,284 |
| `yachiyo-detail13-props-gn-instances.csv` | 2.38 | 21,292配置 |
| `yachiyo-detail13-props-gn-templates.fbx` | 0.79 | - |
| `yachiyo-detail13-props-lights-signals.fbx` | 3.44 | 4,383 |
| `yachiyo-detail13-props-poles-part01.fbx` | 3.03 | 2,843 |
| `yachiyo-detail13-props-poles-part02.fbx` | 2.69 | 2,510 |
| `yachiyo-detail13-props-poles-part03.fbx` | 11.61 | 2,893 |
| `yachiyo-detail13-props-poles-part04.fbx` | 6.33 | 6,032 |
| `yachiyo-detail13-props-rest.fbx` | 0.65 | 329 |
| `yachiyo-detail13-props-signs-marks.fbx` | 4.88 | 6,550 |
| `yachiyo-detail13-real-shops.fbx` | 11.05 | 2,864 |
| `yachiyo-detail13-riverbanks.fbx` | 2.79 | 1,997 |
| `yachiyo-detail13-roadmarkings-stations.fbx` | 7.36 | 2,727 |
| `yachiyo-detail13-roads-north-instances.csv` | 0.51 | 3,732配置 |
| `yachiyo-detail13-roads-north-templates.fbx` | 0.18 | - |
| `yachiyo-detail13-roads-north.fbx` | 18.58 | 723 |
| `yachiyo-detail13-roads-south-instances.csv` | 0.76 | 5,681配置 |
| `yachiyo-detail13-roads-south-templates.fbx` | 0.18 | - |
| `yachiyo-detail13-roads-south.fbx` | 21.49 | 832 |
| `yachiyo-detail13-rooftop-equipment.fbx` | 6.42 | 1,991 |
| `yachiyo-detail13-schools.fbx` | 4.47 | 1,316 |
| `yachiyo-detail13-station-platforms.fbx` | 7.79 | 1,734 |
| `yachiyo-detail13-station-rail.fbx` | 11.38 | 25 |
| `yachiyo-detail13-surroundings-terrain.fbx` | 18.19 | 97 |
| `yachiyo-detail13-towers.fbx` | 5.46 | 641 |
| `yachiyo-detail13-underground.fbx` | 2.86 | 715 |
| `yachiyo-detail13-water.fbx` | 0.67 | 103 |

検証: 代表パーツ（駅ホーム・建物区画・戸建て屋根・地面）をFBXから再インポートし、
オブジェクト数・フォルダ階層・位置・回転・スケール・頂点カラー・埋め込みテクスチャが
元と一致することを確認済みです。代表区画画像: `yachiyo-detail13-fbx-district-check.png`
（建物＋戸建て屋根FBXを再インポートして描画）。Unity実機での取り込み確認は未実施です。

出典：国土交通省 Project PLATEAU『3D都市モデル（Project PLATEAU）八千代市（2022年度）』を加工して作成／
国土地理院（地理院タイル）https://maps.gsi.go.jp/development/ichiran.html を加工して作成／
© OpenStreetMap contributors (ODbL)。テクスチャ・小物の一部はおちゃさん・ねいろさん制作。
