# Unity × GitHub Copilot：バーチャルオフィス制作ワークショップ

**対象**：Unity未経験のWeb開発エンジニア／主催者  
**推奨時間**：120分（環境構築は前日までに完了）  
**教材種別**：既存のUnityプロジェクトに追加するスターターキット。**ZIP単体はUnityプロジェクトではありません。**  
**前提**：Windows 10/11 または対応するmacOS、Unity Hub、Unity 6.3 LTS、VS Code、GitHub Copilot。  
**制作物**：床・壁・デスク4つ・会議スペース・ラウンジがあり、WASDで歩き回れる3Dオフィス。

> ⚠️ この教材はC#ソースと手順書の静的検査まで行ったサンプルです。現在の実行環境にはUnity Editorがないため、Unity 6.3実機でのコンパイル・画面表示・操作の動作確認は行っていません。主催者は事前リハーサルで検証してください。

## まず読むファイル

| ファイル | 使う人 | 内容 |
| --- | --- | --- |
| `docs/01_SETUP.md` | 全員 | Unityのセットアップと動作確認 |
| `docs/02_ORGANIZER.md` | 主催者 | 講師の事前準備・120分進行・配布ルール |
| `docs/03_EXERCISES.md` | 参加者 | 初級〜発展の改造演習と判定基準 |
| `docs/04_COPILOT_PROMPTS.md` | 全員 | Copilotへの指示例と修正指示 |
| `docs/05_TROUBLESHOOTING.md` | 全員 | よくあるエラーと対処方法 |
| `docs/06_REHEARSAL_CHECKLIST.md` | 主催者 | リハーサル／当日のチェックリスト |
| `.github/copilot-instructions.md` | Copilot | 教材のルール・技術制約 |

## 最短セットアップ（初回は主催者だけで試す）

1. Unity Hubで **Unity 6.3 LTS** をインストール。組織のライセンス条件を事前確認する。
2. Unity Hub → **New project** → **Universal 3D** → 名前 `VirtualOfficeWorkshop` で作成。チーム全員で同じUnityエディターのパッチバージョンを使用する。
3. Unity Editorを閉じ、このZIPの `Assets` と `.github` をプロジェクト直下にコピー。**元の `Assets` ディレクトリ全体を消したり上書き置換したりせず、マージする。**
4. Unityを再起動。スクリプトのインポートが終わり、**Consoleの赤いエラーがゼロ**であることを確認。
5. メニュー **Tools → Virtual Office → Build Starter Office** を実行。初回のみシーンとMaterialを生成。確認ダイアログでOK。
6. 上部の ▶ **Play** を押し、Game画面をクリックして **WASD移動／マウスで視点変更／Shiftで速く移動／Escでカーソル解放**を試す。
7. 再生停止後、**File → Save As...** で `Office_YourName.unity` として別名保存。ビルダー再実行で `OfficeStarter.unity` が上書きされるため、改造したシーンを守る。
8. VS CodeのUnity拡張を追加し、Unityの外部エディターをVS Codeに設定。Copilotに `OfficeSceneBuilder.cs` の家具追加などを依頼。

## 組み立てメニューの制約

- `Tools → Virtual Office → Build Starter Office` は、**新しい空のシーンを作り** `Assets/VirtualOffice/Scenes/OfficeStarter.unity` に**上書き保存**します（確認ダイアログあり）。現在編集中のシーンは最初に保存確認されます。
- ビルダーの家具をコード修正した場合、再実行して差分を再生成できます。**手で配置したオブジェクトは再生成先には引き継がれません。**
- 一度ビルドした後に、参加者それぞれが好きな状態で保存する場合は、必ず**自分のシーン名でSave As**してください。
- 3D家具はUnityの標準図形（Cube / Sphere / Cylinder）で表現。外部アセットのダウンロードや課金は不要です。

## 同梱ソース

```text
Assets/
└─ VirtualOffice/
   ├─ Editor/
   │  └─ OfficeSceneBuilder.cs   ← Toolsメニューでオフィスを作るエディターコード
   ├─ Scripts/
   │  └─ OfficePlayerController.cs ← 一人称視点の移動・操作
   ├─ Materials/               ← 自動生成されるマテリアルの置き場所
   └─ Scenes/                  ← 自動生成されるシーンの置き場所
.github/
└─ copilot-instructions.md    ← Copilotへのプロジェクト指示
```

## チーム配布の推奨順序

1. **主催者**：Unity Hubで正式なプロジェクトを作成 → ZIPを重ねる → Scene Builderを実行 → Console確認 → Gitでコミット。
2. **参加者**：完成済みのGitリポジトリをclone → Unity Hubの **Add project from disk** で開く。これなら参加者がScene Builderを最初から操作する必要はありません。
3. `.gitignore` に沿って `Assets/`、`Packages/`、`ProjectSettings/`、`.meta` ファイルを管理。`Library/`、`Temp/`、`Logs/` はGit管理しない。
4. **主催者と参加者が同時に単一ブランチの `.unity` シーンを編集しない。** 個人ブランチや個人シーンで進めて、発表時に比較する。

## 公式参照先（2026-11-13確認）

- Unity 6 LTS：https://unity.com/releases/unity-6/support
- Unity Hub：https://unity.com/download
- Unity Hub公式チュートリアル：https://learn.unity.com/tutorial/explore-the-unity-hub?version=6.3
- Universal 3D：https://docs.unity3d.com/ja/current/Manual/urp/creating-a-new-project-with-urp.html
- Unity × VS Code：https://code.visualstudio.com/docs/other/unity
- Unityライセンス条件：https://unity.com/pages/license-compliance
