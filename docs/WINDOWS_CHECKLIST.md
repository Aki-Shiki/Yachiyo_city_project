# 四季のWindows PCでやる手順チェックリスト

前提: VCCはWindows 10/11正式対応。SDK導入とアップロードはこのPCで行う。
パスワードやトークンはチャットに書かない。ログインは各公式画面で四季自身が行う。

## 1. 準備

- [ ] VRChat公式から Creator Companion（VCC）をインストール
- [ ] VCCの案内に従い Unity Hub と **Unity 2022.3.22f1** をインストール
      （Hubが勧める最新版やUnity 6を選ばない。作業前にVRChat公式の対応Unityバージョンを再確認）
- [ ] Unity HubにUnity IDでサインインし、Personalライセンスを有効化
      （おちゃのLinux側はライセンス未認証のまま。認証はこのWindows側で完結させる）

## 2. プロジェクト作成

- [ ] VCC「Create New Project」→ **World** テンプレートを選択
- [ ] プロジェクト名（例 `YachiyoCity`）と保存場所を指定して作成
- [ ] 「Open Project」でUnityが開き、Consoleに赤いエラーがないことを確認
- [ ] Unityタイトルバーが `PC, Mac & Linux Standalone <DX11>` になっているか確認

## 3. 雛形・素材の取り込み

- [ ] おちゃの雛形 `yachiyo-unity/Assets/_Yachiyo/` を、プロジェクトの `Assets/` へコピー
      （`Packages/` と `ProjectSettings/` はVCC生成物を上書きしない）
- [ ] もちの街FBX（タイル分割済み）を `Assets/_Yachiyo/Models/City/` へ
- [ ] 小物・車両・テクスチャを各フォルダへ（所在は `ASSET_INVENTORY.md`）
- [ ] FBXのインポート設定確認: Scale 1、向き、法線、マテリアル割り当て
- [ ] シーンに配置し、スポーン地点・地面コライダー・境界を付ける
- [ ] 出典表記（PLATEAU／国土地理院／OSM）をワールド内看板と説明文に入れる

## 4. SDK確認

- [ ] メニュー `VRChat SDK > Show Control Panel` が開く
- [ ] AuthenticationタブでVRChatアカウント（サブアカウント想定）にログイン
- [ ] Builderタブで「Setup Layers for VRChat」等の初期設定を1回実行
- [ ] アップロード権限（Trust Rank等）が足りているか確認
      （足りない場合は無理に上げようとせず、通常プレイの範囲で相談）

## 5. テストビルド

- [ ] Builderからローカルテスト（Build & Test / ローカルクライアント起動）で入れるか確認
- [ ] スポーン位置・落下・コライダー・重さ（fps）・テクスチャ崩れを確認
- [ ] 問題なければ Build & Publish でアップロード（最初はPrivate推奨）
- [ ] ワールド名・説明文・サムネイル・出典表記を入れる

## 困ったら

- UnityがVCCに見つからない／ライセンスが通らない場合は、その画面の文言をそのままおちゃに伝える（パスワードは送らない）。
- SDKの古い unitypackage を重ねて入れない。パッケージ追加はVCCの Manage Packages から。
