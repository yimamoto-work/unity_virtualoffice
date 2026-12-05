# 03｜Unity Cloud・Windowsビルド・実行手順

## 1. 個人Unityプロジェクト

- Unity HubでアカウントとEditorの版を確認する。主催者の報告版：**Unity 6000.6.9f1**。
- Unity Dashboardに個人のCloudプロジェクトを用意し、Editorの`Edit → Project Settings → Services`等でリンク先のProject IDを照合する。
- Unity Authenticationで**Username & Password**を有効にする。
- Unity Multiplayer Services（Sessions / Relay）を使用する。複数人のアプリが**同一Cloud ProjectとEnvironment**を参照していることを確認する。
- `Packages/manifest.json`、`Packages/packages-lock.json`をもとにパッケージバージョンを再現する。

**重要**：個人Unity ID（開発者用）とアプリ内テストユーザーID/PW（Unity Authentication）は別です。実際のパスワードをIssue・README・Copilotに入力しないでください。

## 2. 実行して確認する順序

1. Unity Editorで`Assets/VirtualOffice/Scenes/OfficeOnlineFinalCandidate.unity`を開く。
2. `Console`の赤エラー0件。Playし、初期ログイン画面を確認。
3. テストユーザーAでログイン→オフィス作成→招待コード表示を確認。
4. WindowsアプリBを別プロセス・別テストユーザーで起動し、同じコードで参加。
5. 双方のアバター位置・名前表示・退室、ホスト終了時の案内を確認。
6. 配布時は使用したUnity版、ビルド識別子、ZIPのSHA256、確認結果をリリース情報に記録する。

## 3. Windowsビルド

Unity 6 Editorの`File → Build Profiles`で**実際に使用するWindows Profile**を開く。

- 対象：Windows x86_64 等、必要なPC環境に合ったBuild Profile。
- Scene List：現在追跡されているWindows ProfileはGlobal Scene Listの上書きが無効で、Global Scene Listでは`OfficeOnlineFinalCandidate.unity`が有効です。使用するProfileと起動SceneはUnity Editor上でも必ず確認。
- Build先：Unityプロジェクト外、またはGit除外済みの`Builds/`など。
- 配布単位：`*.exe`と`*_Data`等、Unityが生成した**一式を同じ構成でZIP**。
- Windows Defender/SmartScreen等の警告に備え、趣味の検証用配布物であり署名済みの正式製品ではない旨を説明する。受信者は安全性を確認して実行する。

## 4. クラウド障害／通信切断

- **誤ったID/PW**：入力エラーと接続失敗を区別。
- **ホスト終了**：ゲストの切断案内とロビー復帰を確認。ホスト移行は含まない。
- **Cloud API障害**：ログインやSession作成ができない場合がある。クライアントの再ビルドだけではCloud側障害は復旧しない。
- **異なるCloud Project / Environment**：認証成功でもSession参加できない場合がある。
- **Firewall/通信**：個人ネットワーク・社内ネットワークの制限に影響される。

## 5. Cloudの費用・利用条件

UGSの料金枠とUnity Editorのライセンス条件は別管理。個人PC・個人メールを使用するだけで私的利用と確定するわけではありません。料金・無料枠・サービス提供条件はUnityの現行公式ページで開催前に再確認してください。

- [Unity Cloud Dashboard](https://cloud.unity.com/)
- [Unity Gaming Services](https://unity.com/products/gaming-services)
- [Unity Editor利用規約](https://unity.com/legal/editor-terms-of-service/software)

## 6. 起動Scene切替／ロールバック

問題が出たら、**Editorで**`Scenes/Archive/OfficeOnlineRefined.unity`を開いて確認し、Windows Build Profileの起動Sceneも合わせて変更します。既存Windowsビルドが稼働中なら、安定版ZIPを再配布して切り戻します。Cloud側の設定は勝手に戻さず別途確認します。
