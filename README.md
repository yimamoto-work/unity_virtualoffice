# Virtual Office Lite — v0.3.0 安定版

## このアプリでできること

- Unity Authenticationによる検証用ユーザー名／パスワード登録・ログイン
- Unity Multiplayer Services（Sessions / Relay）を使うホスト作成・参加コード入室
- Netcode for GameObjectsを使うCapsuleアバター表示と移動同期
- 受付・執務・会議室・ラウンジのある3Dオフィス、ESCメニュー、入退室・切断案内
- Windowsアプリとしてのビルド（主催者の環境で稼働報告あり）

**対象外**：社員限定認可、企業SSO、音声・映像会議、常設サーバー、ホスト移行、パスワード再発行、監査基盤。趣味の検証用デモです。

## 安定版のScene構成

| 役割 | Scene | 扱い |
|---|---|---|
| **起動Scene** | `Assets/VirtualOffice/Scenes/OfficeOnlineFinalCandidate.unity` | v0.3.0安定版で使用。既存参照を避けるためファイル名は維持 |
| ロールバックScene | `Scenes/Archive/OfficeOnlineRefined.unity` | 切り戻し・FinalCandidateの生成元 |
| オフライン教材 | `OfficeStarter.unity` | 初学者向け教材として保持 |

過去の工程Sceneは`Assets/VirtualOffice/Scenes/Archive/`にまとめています。生成ツールやQAの参照元として残しており、通常は`OfficeOnlineFinalCandidate.unity`を開いてください。Windows Build ProfileはGlobal Scene Listを上書きせず、FinalCandidateが有効です。

## Hierarchyの見方

現行Sceneの主要グループは、名前で役割が分かるようにしています。

- `Room shell - 床・壁・基本形状`: 床や壁など、部屋の土台
- `Office layout - 家具・各エリア`: 執務机、会議室、ラウンジ、受付
- `Interior & lighting - 内装・天井・照明`: 天井、内装、照明
- `Signs & wayfinding - 案内サイン・ロゴ`: 部屋の案内やロゴ

家具は基本的に見た目のための配置で、Colliderがあっても操作機能があるとは限りません。机は現行Sceneの`WorkDesk` Prefabを使っています。Archive内やオフライン教材Sceneは、過去の生成ツールとの互換性のため旧名を保っています。

## 読む順番

| 対象 | 資料 |
|---|---|
| **主催者：導入・引継ぎ** | [00 導入と移行](docs/guide/00_MIGRATION_AND_INSTALL.md) |
| 全員：構成とコード | [01 アーキテクチャとコードマップ](docs/guide/01_ARCHITECTURE_AND_CODE.md) |
| Unity初学者 | [02 ツール・PHPエンジニア向け比較](docs/guide/02_UNITY_FOR_PHP.md) |
| 主催者：Cloud・Windows | [03 Cloud・ビルド運用](docs/guide/03_CLOUD_BUILD_AND_RUN.md) |
| 主催者：変更運用 | [04 Git・変更・障害時復元](docs/guide/04_GIT_CHANGE_OPERATIONS.md) |
| **参加者：ツール導入・環境構築** | [Workshop参加者向けセットアップガイド](docs/workshop/00_SETUP_GUIDE.md) |
| 参加者：演習 | [参加者ワークブック](docs/workshop/PARTICIPANT_WORKBOOK_v030.md) |


## 注意

- **Unity Authenticationの検証用ID/PWやトークンはGitへ入れない**。Cloud Project IDは秘密鍵ではありませんが、どの個人プロジェクトを共有するかは管理してください。
- 通常、`Assets/`と対応`.meta`、`Packages/`、共有`ProjectSettings/`をGit管理し、`Library/`などのキャッシュとビルド出力は除外します。
- 生のログには環境情報・トークン等が含まれる可能性があるので、共有前にマスキングします。
- 旧Scene／Prefab／生成Materialは、参照関係を確認するまでは削除しません。
- 講義スライドの基本図は初期バージョン基準です。v0.3の差分は補遺を参照してください。

ライセンス／料金／公式サービス条件は変更され得ます。個人趣味としての実際の利用主体・用途・収益資格を事前に確認し、会社の業務利用へ転用する場合は再評価してください。
