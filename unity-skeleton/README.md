# 八千代市ワールド Unityプロジェクト雛形

もち制作のPLATEAU八千代市モデルをVRChatワールド化するための、受け皿の雛形（2026-12-21作成）。

## 大事な前提（実確認済み）

- おちゃのPC（Linux）には Unity **2022.3.22f1**（VRChat対応版）があるが、**ライセンス未認証**。
- 2026-12-21に batchmode で `-createProject` を実試行した結果、即失敗：
  `No valid Unity Editor license found. Please activate your license.` / `No ULF license found`
  → この環境ではUnityエディタによるプロジェクト生成・シーン作成・ビルドはできない。
- したがってこのフォルダは**手作業で用意した雛形**であり、Unityで開いて動作確認したものではない。
- **VRChat SDKはここに入っていない。** SDKは VCC（VRChat Creator Companion、Windows正式対応）経由で入れるのが正規手順。怪しい配布元や古い unitypackage を重ねて入れない。
- 最終的なプロジェクト作成・SDK導入・テストビルド・アップロードは **四季のWindows PC + VCC** で行う（`WINDOWS_CHECKLIST.md`）。

## 使い方（要約）

1. 四季のWindows PCで VCC から **World** テンプレートで新規プロジェクトを作る（SDK入り）。
2. そのプロジェクトの `Assets/` に、この雛形の `Assets/_Yachiyo/` を丸ごとコピーする。
   - この雛形の `Packages/manifest.json` と `ProjectSettings/` は**上書きしない**（VCCが作ったものを正とする）。雛形側は「何が入る想定か」の参考。
3. もちの街FBXとおちゃの素材を `_Yachiyo/Models/`・`Textures/` に入れて配置する。
4. SDK Control Panel で Builder → テストビルド／アップロード。

## フォルダ構成

```
Assets/_Yachiyo/
  Scenes/          ワールドシーン（VCCテンプレートのシーンを複製してここへ）
  Models/City/     もちの街FBX（タイル分割したもの）
  Models/Props/    街の小物・駅まわり・交差点小物など
  Models/Vehicles/ 日本車・バス・救急車など
  Textures/Building/ 建物ファサード（表・横・裏）
  Textures/Ground/   地面テクスチャ
  Textures/Signs/    標識・路面標示
  Textures/Aerial/   航空写真タイル（使う場合）
  Materials/       Unity側で作るマテリアル
  Prefabs/         配置用プレハブ
  Scripts/         UdonSharp等（SDK導入後に追加）
  Audio/           環境音など
Packages/manifest.json      雛形（参考。VCC生成物を優先）
ProjectSettings/ProjectVersion.txt  2022.3.22f1 固定の目印
Docs/                       受け渡し仕様・チェックリストのコピー置き場
```

## 関連ドキュメント

- `HANDOFF_FROM_BLENDER.md` … もちのBlender街 → Unity 受け渡し仕様
- `WINDOWS_CHECKLIST.md` … 四季のWindows PCでやる手順チェックリスト
- `ASSET_INVENTORY.md` … 既存素材（FBX／テクスチャ）の所在一覧
- `ProjectSettings/README-ProjectSettings.md` … ProjectSettingsの要点（手書きしない理由含む）
