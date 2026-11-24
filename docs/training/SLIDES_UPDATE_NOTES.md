# PHPエンジニア向け講義スライド — v0.3.0補遺

同梱の`unity_for_php_engineers_release_extended.pptx`／PDFは、**基礎技術と開発工程を説明する既存の46枚**です。現行のv0.3-7に合わせた全面改訂ではないため、以下を講師が補足してください。

| スライドに出てくる古い説明 | v0.3.0での補足 |
|---|---|
| `OfficeOnline.unity`が起動Scene | 正式候補は`OfficeOnlineFinalCandidate.unity` |
| IMGUI `OnGUI()`が主要UI | v0.3ではUI ToolkitのUXML/USS + `OfficeOnlineUi.cs`。旧`OnGUI`は互換・復旧用の一部に残り得る |
| Cube中心のオフィス | v0.3-4以降、家具Prefab、Material、生成Texture、天井、照明、サインを改善 |
| `OfficeOnlineApp.cs`がすべてのUIを持つ | 認証・Sessionは同ファイル、見た目・画面操作は`OfficeOnlineUi.cs`へ分離 |
| 「デモSceneを生成してから毎回使う」 | v0.3の参加者は**完成済みSceneを開くだけ**。生成メニューは操作しない |
| `OfficeOnlinePolished`の旧構造QA | 最終候補用の別QAを使用。旧QAのPASSは正式候補のPASSとは異なる |
| Window Buildの起動Scene | Windows用Build ProfileのScene ListでFinalCandidateが先頭・有効 |

勉強会ではスライドだけでなく、現在のUnity EditorでHierarchy／Inspectorを実演してください。
