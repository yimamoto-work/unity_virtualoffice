# 02｜UnityツールとPHPエンジニア向け基本解説

## 各ツールの役割

| ツール | 主な操作 | PHP開発での近い体験 |
|---|---|---|
| Unity Hub | Editor版のインストール・プロジェクト起動・ライセンス | PHPランタイム管理やプロジェクトランチャー（直接の同等物ではない） |
| Unity Editor | Scene、Hierarchy、Inspector、Prefab、Material、Play、Build Profiles | IDE＋GUI設計ツール＋実行環境を統合したもの |
| VS Code | C#コード編集・検索・差分表示 | 普段のPHP編集と共通 |
| GitHub Copilot | コード理解・小規模変更の支援 | PHPのCopilotと共通。EditorのSceneを自動変更できるとは限らない |
| Git/GitHub | C#・Scene・Prefab・`.meta`・設定のバージョン管理 | PHPプロジェクトのGit運用と共通 |
| Unity Dashboard | Cloudプロジェクト・認証・Sessions等の設定 | クラウド管理コンソールに近い |

## Unity Editorの主要エリア

| エリア | 役割 | 今回の確認例 |
|---|---|---|
| Hierarchy | 開いているSceneのGameObject一覧 | `Online - UI Toolkit v0.3` や受付・椅子などを探す |
| Scene | 編集視点の3D空間 | 家具の位置や向きを確認する |
| Game | 実行ユーザーに見える画面 | ログイン・HUD・FPS・カメラ視点の確認 |
| Inspector | 選択したGameObject/AssetのComponent・値 | Material、Transform、UIDocument、Settingsを確認 |
| Project | Assets内の資産一覧 | Prefab/Scene/Material/UXML/USSを探す |
| Console | コンパイル、実行例外、Diagnostics | エラー0件を確認する |

## PHPの処理との決定的な違い

**PHP**：Webリクエスト→処理→HTTPレスポンスという単位で設計することが多い。

**Unity**：Sceneを開く→Componentの`Awake`/`Start`等→`Update`を繰り返す→ユーザー入力/ネットワークイベントが随時起きる。`NetworkBehaviour`では`OnNetworkSpawn`等のネットワークライフサイクルもある。

```csharp
public class Example : MonoBehaviour
{
    private void Start() { Debug.Log("started"); }
    private void Update() { /* 有効な間、通常毎フレーム */ }
}
```

SceneのオブジェクトにこのComponentがアタッチされていなければ、ファイルがあるだけではゲームの動作になりません。

## やってはいけない操作

- `OfficeOnlineSceneBuilder`や古い`Build ...`メニューを、共通FinalCandidate Sceneに向けて不用意に実行する。
- `.unity`だけGitコミットし、関連するPrefabや`.meta`を忘れる。
- 既存のネットワーク通信・認証処理を理由なくCopilotに一括書換えさせる。
- 自分が未確認のUnity Cloud設定をリポジトリ内の秘密情報に転記する。

講義スライドは`docs/training/unity_for_php_engineers_release_extended.pptx`。**基本説明は有用ですが、古いv0.2 Sceneが例示される箇所はv0.3補遺で読み替えてください。**
