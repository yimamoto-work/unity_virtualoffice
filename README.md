# Virtual Office Lite v0.3.0 — リリース候補

> **現在の状態**：v0.3-7の主催者環境での動作報告あり。**v0.3.0の正式リリースは、Windows・2クライアント・クリーンclone等の受入結果を記録した後**に判断してください。
>
> このREADMEは2026-11-23時点で共有された教材・パッチを統合したものです。実際のGit作業ツリー全体は未取得のため、現在の設定との差異がある場合は現物を優先し記録してください。

## このアプリでできること

- Unity Authenticationによる検証用ユーザー名／パスワード登録・ログイン
- Unity Multiplayer Services（Sessions / Relay）を使うホスト作成・参加コード入室
- Netcode for GameObjectsを使うCapsuleアバター表示と移動同期
- 受付・執務・会議室・ラウンジのある3Dオフィス、ESCメニュー、入退室・切断案内
- Windowsアプリとしてのビルド（主催者の環境で稼働報告あり）

**対象外**：社員限定認可、企業SSO、音声・映像会議、常設サーバー、ホスト移行、パスワード再発行、監査基盤。趣味の検証用デモです。

## 正式採用するScene

| 役割 | Scene | 扱い |
|---|---|---|
| **正式候補・起動対象** | `Assets/VirtualOffice/Scenes/OfficeOnlineFinalCandidate.unity` | v0.3.0ではこれを選択。必要なら後日安定した名称へ改名するが、今は参照破壊を避けるため**改名しない** |
| 直前の正常版 | `OfficeOnlineRefined.unity` | ロールバック用に保持 |
| v0.3-5 | `OfficeOnlineInterior.unity` | 旧検証Scene、削除保留 |
| v0.3-4 | `OfficeOnlinePolished.unity` | 旧構造QAの対象、削除保留 |
| v0.3-2 | `OfficeOnlineStyled.unity` | 旧検証Scene、削除保留 |
| v0.2 | `OfficeOnline.unity` | 旧検証Scene、削除保留 |
| 初期教材 | `OfficeStarter.unity` | オフライン教材、削除保留 |

**重要**：Unity 6のWindows用Build ProfileのScene ListはGlobal Scene Listとは異なる可能性があります。**起動SceneがFinalCandidateであることを実画面で確認**してください。

## 読む順番

| 対象 | 資料 |
|---|---|
| **主催者：導入・引継ぎ** | [00 導入と移行](docs/guide/00_MIGRATION_AND_INSTALL.md) |
| 全員：構成とコード | [01 アーキテクチャとコードマップ](docs/guide/01_ARCHITECTURE_AND_CODE.md) |
| Unity初学者 | [02 ツール・PHPエンジニア向け比較](docs/guide/02_UNITY_FOR_PHP.md) |
| 主催者：Cloud・Windows | [03 Cloud・ビルド運用](docs/guide/03_CLOUD_BUILD_AND_RUN.md) |
| 主催者：変更運用 | [04 Git・変更・障害時復元](docs/guide/04_GIT_CHANGE_OPERATIONS.md) |
| 参加者：勉強会 | [演習手順](docs/workshop/HANDS_ON.md) / [Copilotプロンプト](docs/workshop/COPILOT_PROMPTS.md) |
| 主催者：リリース判定 | [受入試験](docs/release/ACCEPTANCE_GATE.md) / [リリース記録](docs/release/RELEASE_RECORD_TEMPLATE.md) |
| 講師向け資料 | [講義スライド（PHPエンジニア向け・46枚）](docs/training/unity_for_php_engineers_release_extended.pptx) / [PDF](docs/training/unity_for_php_engineers_release_extended.pdf) / [v0.3補遺](docs/training/SLIDES_UPDATE_NOTES.md) |

## 主催者が行う最短手順

1. `git status --short`が空であることを確認して、リリース準備ブランチを作成。
2. `tools/consolidate.py --check <Unityプロジェクトの絶対パス>` で導入前確認。
3. `tools/consolidate.py --apply <Unityプロジェクトの絶対パス>` で**ドキュメントのみを旧版から退避・統合**。現状の`Assets`を上書きしません。追加QAスクリプトは明示選択で別途コピーできます。
4. Unityで `OfficeOnlineFinalCandidate.unity` を開き、v0.3-7の既存構造QAと追加のv0.3.0構造QAを実行。
5. Windows版・2クライアント・切断・画面解像度・クリーンcloneを検証し、結果を受入試験表へ記入。
6. 条件を満たしてからコミット／PR／`v0.3.0`タグ／Windows ZIP配布。

## 注意

- **Unity Authenticationの検証用ID/PWやトークンはGitへ入れない**。Cloud Project IDは秘密鍵ではありませんが、どの個人プロジェクトを共有するかは管理してください。
- 通常、`Assets/`と対応`.meta`、`Packages/`、共有`ProjectSettings/`をGit管理し、`Library/`などのキャッシュとビルド出力は除外します。
- 生のログには環境情報・トークン等が含まれる可能性があるので、共有前にマスキングします。
- 旧Scene／Prefab／生成Materialは**動作するGit cloneで依存関係を確認するまでは削除しません**。
- 講義スライドの基本図は初期バージョン基準です。v0.3の差分は補遺を参照してください。

ライセンス／料金／公式サービス条件は変更され得ます。個人趣味としての実際の利用主体・用途・収益資格を事前に確認し、会社の業務利用へ転用する場合は再評価してください。
