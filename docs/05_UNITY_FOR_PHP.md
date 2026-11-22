# 05｜PHP/DrupalエンジニアのためのUnity入門

## 1. ツールの役割

| ツール | 用途 | PHP開発で例えると |
|---|---|---|
| Unity Hub | Editorの配布・バージョン・ライセンス管理 | PHPの実行環境管理ツールに近い |
| Unity Editor | Scene、GameObject、Materialの編集、Play、Build | IDEと画面ビルダーと実行機能を合わせたもの |
| VS Code | C#の編集・検索・Git差分 | 普段の開発エディター |
| GitHub Copilot | コードの説明・変更・レビュー補助 | 普段のCopilotと同じ。動作保証はしない |
| Git/GitHub | ソース・Prefab・Scene・設定の管理 | 普段のGitと同じ。`.meta`の扱いが重要 |
| Unity Cloud | 認証・参加コード・通信サービス | BaaSに近い。Unity Editorとは別サービス |
| DDEV | PHP/Node等のWeb環境 | 本教材では不要 |

## 2. Unity Editorの6つの画面

```text
┌──────────────────────── Unity Editor ───────────────────────┐
│ Hierarchy（Scene内の木構造） │ Scene（編集）                │
│                              │ Game（Playの実画面）         │
├──────────────────────────────┼──────────────────────────────┤
│ Project（ファイル/Assets）    │ Inspector（選択物の設定）    │
├──────────────────────────────┴──────────────────────────────┤
│ Console（警告・エラー・ログ）                                  │
└───────────────────────────────────────────────────────────────┘
```

- **Hierarchy**：現在開いているScene内のGameObject一覧。OnlineならNetworkManagerやLogin UIを見つける。
- **Scene**：編集者のカメラで配置を確認・調整する画面。
- **Game**：Play時にユーザーが見る画面。WASD操作はここで確認。
- **Inspector**：選択したGameObjectのTransform、Component、設定値を見る。
- **Project**：C#、Scene、Prefab、Material、`.meta`などのAssetsを探す。
- **Console**：C#コンパイルエラー・例外・警告を読む。

詳細な画面イメージは[講義スライド](training/unity_for_php_engineers_release_extended.pptx)を参照してください（概念再現図であり、Unityの実機画面そのものではありません）。

## 3. コード体系・配置の考え方

| Unity要素 | 実体 | PHP/Drupal側の近い考え |
|---|---|---|
| `.cs` | C#で書く処理・コンポーネント | `.php` のクラス |
| `.unity` | Scene構成・配置・参照 | 画面構成+設定の一部 |
| `.prefab` | 再利用できるオブジェクト構成 | コンポーネントのテンプレート |
| `.mat` | 色・質感などの設定 | テーマの外観要素 |
| `.meta` | AssetのGUID/参照管理 | PHPには直接の対応物が少ない。**Gitで必須** |
| `Packages/manifest.json` | 依存パッケージ | `composer.json` に近い |
| `Packages/packages-lock.json` | 解決済み依存 | `composer.lock` に近い |
| `ProjectSettings/` | Editor/Build/プロジェクト設定 | settings系＋開発環境設定に近い |

### コンパイルとフレーム更新

PHPは一般にHTTPリクエストごとに起動されます。一方UnityではC#スクリプトがUnity Editor／Playerの実行環境で動き、GameObjectにComponentとして設定されていることが必要です。

```csharp
// 教育用の短い例：実教材とは別コード
public class SpinExample : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(0f, 30f * Time.deltaTime, 0f);
    }
}
```

`Update()`は毎フレーム呼ばれ、`Time.deltaTime`はフレーム時間差を考慮するためのものです。オンライン版ではさらに `NetworkBehaviour`、`OnNetworkSpawn()`、`IsOwner` といった「誰のオブジェクトか」の概念が増えます。

## 4. どこを触ると何が変わる？

- `OfficeSceneBuilder.cs`：オフライン版の家具を**Editorメニューから再生成**する。
- `OfficeOnlineSceneBuilder.cs`：オフラインSceneを基にOnline Scene/Prefabを用意する（**上書き注意**）。
- `OfficeOnlineApp.cs`：ID/PW、部屋の作成・参加、ログアウト画面。
- `OfficeOnlinePlayer.cs`：個々のCapsuleの移動・Camera・名前。
- `OfficeOwnerNetworkTransform.cs`：アバターの位置同期。
- `OfficeOnline.unity` / `OnlinePlayer.prefab`：実際にGameObjectにどのComponentを持たせたか。

## 5. HTML/CSS中心の開発と違うチェックポイント

- PlayできてもWindowsビルドが成功するとは限らない。
- Sceneの構成やPrefab参照が壊れると、C#が正しくても動かない。
- 他人のアバターは別PCで検証しないと不具合に気づきにくい。
- Position/Rotationは3D空間の数値であり、ブラウザーのレイアウトとは別の座標系。
- ConsoleだけでなくInspectorのComponent設定を見る。

スライド版：[PPTX](training/unity_for_php_engineers_release_extended.pptx) / [PDF](training/unity_for_php_engineers_release_extended.pdf)
