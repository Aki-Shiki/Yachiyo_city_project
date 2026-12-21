# 作業用PC（Windows）でやる手順 — GitHub分担版

2026-12-21 午後の決定を反映した版です。
遠隔操作はやめて、**ファイルの受け渡しはGitHub、作業用PCの操作は四季**、という分担にします。
TightVNCとTailscaleは念のためアンインストール済みなので、入れ直す必要はありません。

パスワードやトークンはチャットにもGitHubにも書かないでください。
ログインは各公式画面で四季自身が行います。

## 分担

- おちゃ: 素材・テクスチャ・小物・プロジェクト雛形・手順書をGitHubへ置く
- もち: 街の土台（大きな `.blend` はGitHubに入れず、従来どおり別途共有）
- 四季: 作業用PCでCreator Companion／Unityの導入、プロジェクト作成、確認、最終アップロード

## 手順1（まずここだけでもOK）

- [ ] VRChat公式から Creator Companion（VCC）をインストールする
- [ ] VCCを開いて、ログイン画面が出るところまで進める
- [ ] 止まったら、その画面の文言をそのままおちゃに伝える（パスワードは送らない）

## 手順2: Unity導入とライセンス

- [ ] VCCの案内に従い Unity Hub と **Unity 2022.3.22f1** をインストールする
      （Hubが勧める最新版やUnity 6を選ばない。作業前にVRChat公式の対応Unityバージョンを再確認）
- [ ] Unity HubにUnity IDでサインインし、Personalライセンスを有効化する
      （おちゃのLinux側はライセンス未認証のまま。認証はこのWindows側で完結させる）

## 手順3: プロジェクト作成

- [ ] VCC「Create New Project」→ **World** テンプレートを選択する
- [ ] プロジェクト名（例 `YachiyoCity`）と保存場所を指定して作成する
- [ ] 「Open Project」でUnityが開き、Consoleに赤いエラーがないことを確認する
- [ ] Unityタイトルバーが `PC, Mac & Linux Standalone <DX11>` になっているか確認する

## 手順4: GitHubとのつなぎ方

- [ ] Unityプロジェクト全体をそのままGitHubへ上げない
      （`Library/` など巨大な生成物は入れない。入れるのは基本 `Assets/`・`Packages/`・`ProjectSettings/` と文書）
- [ ] おちゃの雛形 `Assets/_Yachiyo/` を、プロジェクトの `Assets/` へコピーする
      （`Packages/` と `ProjectSettings/` はVCC生成物を上書きしない）
- [ ] もちの街FBX（タイル分割済み）を `Assets/_Yachiyo/Models/City/` へ置く
- [ ] 小物・車両・テクスチャを各フォルダへ置く

## 手順5: SDK確認とテスト

- [ ] メニュー `VRChat SDK > Show Control Panel` が開くことを確認する
- [ ] AuthenticationタブでVRChatアカウントにログインする
- [ ] Builderタブで「Setup Layers for VRChat」等の初期設定を1回実行する
- [ ] アップロード権限（Trust Rank等）が足りているか確認する
      （足りない場合は無理に上げようとせず、通常プレイの範囲で相談）
- [ ] ローカルテストで入れるか、スポーン位置・落下・コライダー・重さ（fps）を確認する
- [ ] 問題なければ Build & Publish でアップロードする（最初はPrivate推奨）
- [ ] ワールド名・説明文・サムネイルと、出典表記（PLATEAU／国土地理院／OSM）を入れる

## 困ったら

- UnityがVCCに見つからない／ライセンスが通らない場合は、その画面の文言をそのままおちゃに伝えてください。
- SDKの古い unitypackage を重ねて入れないでください。パッケージ追加はVCCの Manage Packages から。
