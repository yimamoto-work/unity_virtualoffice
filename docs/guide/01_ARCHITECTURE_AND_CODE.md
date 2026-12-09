# 01｜システム構成・Unityコードマップ（v0.3-7ベース）

## 全体構成

```mermaid
flowchart TB
  A[Unity Editor / Windows A<br/>ホスト] <--> C[Unity Multiplayer Services<br/>Sessions + Relay]
  B[Windows B<br/>参加者] <--> C
  A --> D[Unity Authentication]
  B --> D
  A <-->|Netcode for GameObjects<br/>アバター位置などの同期| B
```

注：A↔Bは**論理的なゲーム状態の同期**です。実際のパケットはRelay等の通信基盤を経由します。ホストPC終了時には利用者が継続できない場合があります。

## 機能と責務

| 責務 | ファイル/Asset | 説明 |
|---|---|---|
| 認証・セッション | `Online/Scripts/OfficeOnlineApp.cs` | Unity Servicesの初期化、ID/PW、ルーム作成・参加・退室、切断時の処理 |
| UI表示 | `Online/Scripts/OfficeOnlineUi.cs` | UXMLの入力・ラベル・画面遷移、ESCメニュー、エラー案内 |
| UI構造・外観 | `Online/UI/OfficeOnline.uxml` / `.uss` | WebのHTML/CSSに近い役割（同一ではない） |
| HUD可読性 | `Final/Runtime/OfficeV037HudReadability.cs` / `Final/UI/OfficeV037HudReadable.uss` | 追加USSをUIDocumentへ適用 |
| ローカル入力・アバター | `Online/Scripts/OfficeOnlinePlayer.cs` | プレイヤー移動・Camera・表示名など |
| 移動同期 | `Online/Scripts/OfficeOwnerNetworkTransform.cs` | オーナー主導の位置・向き同期 |
| ネットワーク設定 | `Prefabs/OnlinePlayer.prefab`、Scene内`NetworkManager` | Prefab登録とNetworkObject |
| 空間の造形 | `Polished/Generated/*` | 家具Prefab、Material、TextureがSceneに利用される |
| 天井・照明・サイン | `Interior/`、`Refined/` | 設置・補正用Editorスクリプト／設定 |
| 最終配置 | `Final/` + `OfficeOnlineFinalCandidate.unity` | 椅子整列、受付の視線確保、HUDの最終調整 |
| オフライン教材 | `Editor/OfficeSceneBuilder.cs`、`Scripts/OfficePlayerController.cs` | v0.2以前の比較用実装 |

## Sceneの構成

```text
OfficeOnlineFinalCandidate.unity
├─ Online - NetworkManager (Unity Services)
├─ Online - Login & Session UI
├─ Online - UI Toolkit v0.3
├─ Room shell - 床・壁・基本形状
├─ Office layout - 家具・各エリア
│  ├─ 02 - Workstations
│  ├─ 03 - Glass meeting suite
│  ├─ 04 - Lounge
│  ├─ 05 - Reception
│  └─ 06 - Greenery
├─ Interior & lighting - 内装・天井・照明
└─ Signs & wayfinding - 案内サイン・ロゴ
```

家具Prefabは見た目と配置が中心です。Colliderが付くオブジェクトもありますが、机で作業するなどの操作機能を意味するものではありません。現行Sceneの机は`WorkDesk` Prefabで、古い`Desk A`は使用していません。

Archive内やオフライン教材Sceneは生成工程の履歴・ツールとの互換性を保つため、旧名のままです。`OfficeV037Finalizer`で最終候補を新規作成すると、上記の用途名へ変換して保存します。過去Sceneの名前や参照は一括変更しないでください。

## PHP/Drupalとの対応（あくまで概念比較）

| PHP/Drupal | Unity | 違い |
|---|---|---|
| 画面/ページルート | Scene | 3D空間・Camera・照明・ネットワークObjectも含む |
| Twig / HTML | UXML | UI Toolkitの要素ツリーを定義 |
| CSS | USS | 一部似ているがWeb CSSと完全互換ではない |
| Controller / Service | C# MonoBehaviourなど | `Start`/`Update`/イベント駆動で継続稼働 |
| 再利用テンプレート | Prefab | 3DオブジェクトとComponent構成の再利用 |
| プラグイン | Component | GameObjectへの機能組込みが中心 |
| DBテーブル | 保存API / 認証サービス / Sceneなど | Sceneは通常データベースの代替ではない |
| PHPUnit / Cypress | Unity Test Framework / 手動実機 | UI・描画・通信は対象環境の確認が重要 |

## v0.3-7特有の注意

- Editorの`Tools → Virtual Office → v0.3-x`は**開発時のScene生成・編集用**。Windowsプレイヤー実行時に毎回動くものではありません。
- 最終Sceneを継続使用する限り、過去Scene生成メニューを再実行しないでください。
- `OfficeV037HudReadability`はRuntime Componentで、USSを読み込むため、**C#とUSSの両方をGit管理**します。
- 一部のScriptableObject設定は生成時の値を保持します。Inspector変更が既存Sceneに自動反映されるとは限りません。
- 認証IDとアバターの表示名は別概念で、表示名を権限判定に使いません。
- 今回はホスト主導のPoCであり、サーバー権威型の不正操作対策はありません。
