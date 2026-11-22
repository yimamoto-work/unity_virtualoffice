# 02｜システム構成・Unityコード体系

## 1. アーキテクチャ

```mermaid
flowchart TB
    subgraph Clients[Unityクライアント]
       A[PC A: Editor/Windows\nホスト]
       B[PC B: Windows\n参加者]
    end
    AUTH[Unity Authentication\nID/パスワード]
    MPS[Unity Multiplayer Services\nSessions/Relay]
    A <-->|認証| AUTH
    B <-->|認証| AUTH
    A <-->|セッション/同期通信| MPS
    B <-->|セッション/同期通信| MPS
```

**ログイン**はUnity Authentication、**部屋・参加コード**はSessions、**通信中継**はRelay、**Capsuleの位置・見た目の同期**はNetcode for GameObjectsが担当します。常設専用サーバーや独自DBは初期版にはありません。ホストPCが終了すると参加者も基本的に継続できません。

## 2. どのファイルが何を担当するか

| 対象 | 役割 | 動作するタイミング |
|---|---|---|
| `OfficeSceneBuilder.cs` | オフラインの床・壁・机の生成 | Unity Editorのメニュー実行時 |
| `OfficePlayerController.cs` | オフライン操作 | Play中、主にフレーム更新 |
| `OfficeOnlineSceneBuilder.cs` | `OfficeStarter`からオンラインScene・Prefabを作る | Editorのメニュー実行時 |
| `OfficeOnlineApp.cs` | UGS初期化、ログイン、部屋作成・参加・退出、IMGUI | Play中 |
| `OfficeOnlinePlayer.cs` | ownerプレイヤーの移動、Camera、表示名 | Play中、ネットワーク参加中 |
| `OfficeOwnerNetworkTransform.cs` | ownerの位置・向きを同期 | Play中、ネットワーク参加中 |
| `OfficeOnline.unity` | オブジェクト配置とComponent参照を保持 | Scene読込時 |
| `OnlinePlayer.prefab` | ネットワークプレイヤーの雛型 | 参加時に生成 |

## 3. Unityの概念とPHP/Drupalとの比較

| PHP/Webでの考え方 | Unityの考え方 | 厳密な違い |
|---|---|---|
| 画面・ページ | Scene | 3D空間やカメラ、光源、UIも含む |
| UI部品 | GameObject | Componentを付ける実体・コンテナ |
| クラスやプラグイン | Component / MonoBehaviour | GameObjectへ振る舞い・状態を取り付ける |
| 再利用部品 | Prefab | オブジェクト構造と設定値のテンプレート |
| CSS・テーマの外観 | Material / Shader | 3D表面の色・光の反射などを制御 |
| Controllerのリクエスト処理 | `Start` / `Update` / `OnNetworkSpawn` | 常時更新・ネットワークイベントが中心 |
| DB上の保存状態 | Scene / NetworkVariable / Cloud Save | Sceneは設計時、NetworkVariableは一時同期、保存DBとは別 |
| エラーログ | Console | C#コンパイル、例外、Unity SDKのログ |

`Scene` は「HTMLページ」、`Prefab` は「Twigコンポーネント」と**完全には一致しません**。比較は入門時のイメージに留めてください。

## 4. C#・実行ライフサイクル

```csharp
public class ExampleComponent : MonoBehaviour
{
    private void Start() { /* 開始時の初期化 */ }
    private void Update() { /* 有効な間、原則毎フレーム */ }
}
```

- PHPではHTTPリクエストごとに処理が走る設計が一般的です。
- Unityはゲームループに従って更新されます。`Update()`では入力や視点の更新などを行います。
- ネットワークプレイヤーの場合、`OnNetworkSpawn()` 等のネットワークライフサイクルも加わります。
- `MonoBehaviour` / `NetworkBehaviour` のスクリプトはGameObjectにComponentとして追加されます。
- スクリプトが存在するだけでは必ずしも呼ばれません。Scene内のGameObjectへのアタッチと有効状態が重要です。

## 5. 今回の認証・接続処理

`OfficeOnlineApp.cs` の主な流れ：

```text
Start()
  └ UnityServices.InitializeAsync()
        └ Username / Password → SignInAsync()
              ├ SignUpWithUsernamePasswordAsync()（初回）
              └ SignInWithUsernamePasswordAsync()（既存）
                    └ CreateSessionAsync() または JoinSessionAsync()
                          └ NetworkManager/Netcodeによるプレイヤー生成・同期
                                └ LeaveSessionAsync() → SignOutAsync()
```

**実際のメソッド名**：`SignInAsync(bool create)`、`CreateSessionAsync()`、`JoinSessionAsync()`、`LeaveSessionAsync()`、`SignOutAsync()`。`OnGUI()`は勉強会向けの簡易操作画面です。本格UIを制作する場合はUI Toolkit等への置換を検討します。

## 6. データの保存範囲

| データ | 保存/管理先 | 制約 |
|---|---|---|
| テスト用ID/PW | Unity Authentication | パスワードをGit・設定ファイルに保存しない |
| Unity Player ID | Unity Authentication | 表示名と別。認証／認可の同一視は不可 |
| 表示名 | ローカル入力＋一時同期 | 本人確認済みの氏名ではない |
| セッション参加コード | Sessions | セッション有効期間のみ |
| アバター位置 | Netcode | 一時同期・アプリ終了後は保存されない |
| オフィスの家具 | Unity Scene | Editorで決まる固定配置 |

## 7. 動作確認済みと未確認の境界

- 主催者報告：EditorとWindows版からアクセスできる。
- 未記録：2台別PCでの同時ログイン・双方向同期、再接続耐性、5人同時接続、長時間稼働。
- セキュリティ制約：プライベートセッションは検索抑止であって、会社・会員限定のアクセス制御ではありません。
