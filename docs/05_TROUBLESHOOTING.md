# 05. よくあるトラブルと対処

| 症状 | よくある原因 | 対処 |
| --- | --- | --- |
| Hubでプロジェクトを開けない | Unityのバージョン不一致、ライセンス未認証 | 指定バージョンをインストール。ライセンスを確認。 |
| ToolsメニューにVirtual Officeがない | `.cs` コピー位置違い、コンパイルエラー | `Assets/VirtualOffice/Editor/OfficeSceneBuilder.cs` が存在するか確認し、Consoleの赤エラーを解消。 |
| 画面がピンク色 | Render PipelineとShaderの不一致 | **Universal 3D** で作り直すか、MaterialのShaderを `Universal Render Pipeline/Lit` に変更。 |
| Playしても移動できない | Game画面にフォーカスがない／入力の構成不一致 | Game画面をクリック。Edit → Project Settings → Player → Other Settings → Active Input Handlingを確認（**Both**を選択するか、対応するパッケージを有効にする）。Unity再起動が必要な場合あり。 |
| マウスが画面から離れない | Cursor Lock中 | **Esc** で解放。 |
| WASDが不自然な方向に動く | カメラ回転が大きい、Scene視点とGame視点を混同 | Gameタブを操作。再生を停止し、生成シーンに戻る。 |
| 机の色が変わらない | 既存 `.mat` が優先されている | InspectorでMaterialを変更。ビルダーの `GetMaterial` は既存Materialを再利用するため、コード中の初期色だけ変えても更新されない。 |
| Copilot変更が画面に反映されない | Builderコードを変更したのにシーンを再生成していない | Consoleエラーゼロを確認後にToolsメニューから再生成。**OfficeStarter.unityは上書き**される。 |
| 以前配置した家具が消えた | BuilderでSceneを再生成した | Undoで戻るとは限らない。Gitや別名保存したシーンから復元。次回は個人シーンを保存。 |
| VS CodeでUnity APIが認識されない | Unity拡張／Visual Studio Editorパッケージ／外部エディター設定不足 | Microsoft Unity拡張＋Unity側 `Visual Studio Editor` 2.0.20+ を確認。プロジェクトルートでVS Codeを開く。 |
| Unity Editorが重い | Import中、空き容量不足、PC負荷 | 初回のImportが終わるまで待つ。ほかの重いソフトを閉じる。 |
| GitHubに上げると容量が大きすぎる | `Library/`をコミットした | `.gitignore` を適用し、Unity生成キャッシュをGit管理対象から外す。 |
| 2人が同じSceneを変更して衝突 | Unityのシーンファイルが競合 | 自分専用のシーン名とブランチを使い、統合はデモまたは主催者が管理。 |

## エラー対応の優先順位

1. **Console赤エラー**を一番上から解消する。赤エラーがあるとEditor拡張のメニューが出ない場合がある。
2. Build Starter Officeを再実行すると既存のスターターシーンが上書きされる。自分の作品は別名保存。
3. 入力関係でエラーが出たら **Edit → Project Settings → Player → Other Settings → Active Input Handling** を確認。
4. CopilotにConsoleのエラー文・対象ファイル・Unityバージョンを伝え、変更対象を限定する。
5. 直らなければ主催者の動作済みリポジトリに戻る。
