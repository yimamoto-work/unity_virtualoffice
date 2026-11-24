# 00｜v0.3.0統合・導入ガイド（主催者用）

## 統合の原則

1. **動作確認済みの現物を最優先**：現在の`Assets/`・Scene・Prefab・`Packages/`・`ProjectSettings/`をパッチから再構築しない。
2. **正式起動Sceneを1つ指定**：`OfficeOnlineFinalCandidate.unity`。名前は現段階では変更しない。
3. **旧資料は移動して保持**：v0.2〜v0.3-7の工程別Markdownを`docs/archive/pre-v0.3/`へ退避。`docs/training/`は維持。
4. **再生成メニューは今後の通常操作に使わない**：`Build Starter Office`、`Create POLISHED/INTERIOR/REFINED/FINAL copy`や材質再生成は受講者が操作しない。
5. **削除は後日**：旧Scene・Prefab・Editor生成ツール・生成Texture/Materialの削除は、依存関係とGit clone試験完了後に別Issueで判断。

## インストール対象の定義

この統合ZIPは、**ユーザーの動作確認済みUnityプロジェクトに追加する文書・診断用ツール**です。アプリを丸ごと構成するZIPではありません。

```text
Unityプロジェクト/
├─ Assets/VirtualOffice/
│  ├─ Online/                  # v0.3-3までの認証・UI・移動
│  ├─ Polished/                # 素材と家具の生成資材
│  ├─ Interior/                # 天井・照明
│  ├─ Refined/                 # サイン、椅子・照明補正
│  ├─ Final/                   # v0.3-7の最終調整とHUD
│  ├─ Release/Editor/         # 本キットで任意追加する読み取り専用QA
│  ├─ Scenes/OfficeOnlineFinalCandidate.unity
│  └─ Prefabs/OnlinePlayer.prefab
├─ Packages/
├─ ProjectSettings/
├─ README.md                   # 本キットで統合
└─ docs/
   ├─ guide/                  # 統合版
   ├─ workshop/
   ├─ release/
   ├─ training/               # 講義資料
   └─ archive/pre-v0.3/       # 自動退避した旧Markdown
```

## 手順

1. Unity Editorを閉じる。**Gitコミット済み・作業ツリーがクリーン**なことを確認する。
2. `git switch -c release/v0.3.0`（既存のGitFlowを採用していれば`develop`から起点を調整）。
3. ZIPを任意の作業フォルダーへ展開する。
4. `python tools/consolidate.py --check "C:\\dev\\VirtualOfficeWorkshop"` （PowerShell。Pythonがなければ資料を手作業で移行する）。
5. 差分と旧文書の移動予定を確認し、`python tools/consolidate.py --apply "C:\\dev\\VirtualOfficeWorkshop"`を実行する。
6. **任意**：`overlay/Assets/VirtualOffice/Release/Editor/OfficeV030ReleaseCheck.cs`をプロジェクトへコピーする。Unityに戻りコンパイルエラーが0件か確認。
7. `Tools → Virtual Office → Release v0.3 → Validate ACTIVE final scene (READ ONLY)`を実行（任意ツールを入れた場合）。
8. `File → Build Profiles`でWindows用ProfileのScene Listを確認し、FinalCandidateが先頭・有効になっていることを確認。
9. 手動受入試験→クリーンclone→Gitレビュー→正式版確定。

### 手作業で移行する場合

- 現在のREADMEを`docs/archive/pre-v0.3/README_pre_v030.md`として**退避**。
- 以前の`docs/`直下の版別Markdownを`docs/archive/pre-v0.3/`へ**移動**（移動対象は`tools/consolidate.py --check`で確認）。独自の文書は勝手に移動しない。
- `overlay/README.md`を新READMEに、`overlay/docs/guide`、`workshop`、`release`、`training/SLIDES_UPDATE_NOTES.md`を同じ相対パスへコピー。
- スライドが存在しない場合のみ、同梱した既存の46枚の基本資料を`docs/training/`へ配置。

## UnityのScene・生成コード整理について

| 資産 | v0.3.0時点の方針 | 理由 |
|---|---|---|
| `OfficeOnlineFinalCandidate.unity` | **起動対象**・保持 | v0.3-7の動作確認版 |
| `OfficeOnlineRefined.unity` | 保持 | 直前の切り戻し先 |
| `OfficeOnlineInterior/Polished/Styled/Online.unity` | 保持／配布時は原則不要 | Scene間参照や歴史的動作確認が未検証 |
| `OfficeStarter.unity` | 保持（研修オフライン教材） | 旧教材と初学者用 |
| `Polished/Generated` | **保持** | Final Scene内のMaterial、Prefab、Texture等が参照され得る |
| `Final/UI/OfficeV037HudReadable.uss` | **保持** | HUDの追加スタイル依存 |
| `Final/Runtime/OfficeV037HudReadability.cs` | **保持** | UIDocumentへアタッチされたComponent |
| `Final/Generated/OfficeV037FinalSettings.asset` | 保持 | 再調整・履歴再現用 |
| `*Installer.cs` / `*Finalizer.cs` | 当面保持・初心者編集禁止 | Sceneを再生成すると想定外の差分が出る |

## 特に注意する点

- **既存の`.meta`は変更・削除しない**。アセット移動はUnity Editor上で操作するか、GUID参照を点検する。
- 事前に`git status --short`で作業ツリーがクリーンなことが必要。自動統合ツールはその条件を満たさない場合は終了する。
- 旧ドキュメントを退避しても、Markdown内部の旧相対リンクは切れることがあります。アーカイブは履歴参照用です。
- 本キットはUnityによる自動Build/Profileの書換えを行いません。
