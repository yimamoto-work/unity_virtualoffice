# 00｜v0.3.0導入・引継ぎガイド（主催者用）

## 統合の原則

1. **動作確認済みの現物を最優先**：現在の`Assets/`・Scene・Prefab・`Packages/`・`ProjectSettings/`をパッチから再構築しない。
2. **安定版の起動Sceneを1つ指定**：`OfficeOnlineFinalCandidate.unity`。既存参照を避けるため名前は維持する。
3. **現行の資料を基準にする**：このリポジトリに存在する`README.md`と`docs/`を参照する。旧版資料を別途移行・統合する手順はない。
4. **再生成メニューは今後の通常操作に使わない**：`Build Starter Office`、`Create POLISHED/INTERIOR/REFINED/FINAL copy`や材質再生成は受講者が操作しない。
5. **不要資産の削除は別作業**：旧Scene・Prefab・Editor生成ツール・生成Texture/Materialは、参照関係を確認してから判断。

## インストール対象の定義

このリポジトリはUnityプロジェクト本体と、参加者・主催者向けの文書を含みます。既存プロジェクトへの部分コピーや、外部ZIPからの統合は必要ありません。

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
├─ README.md
└─ docs/
   ├─ guide/
   ├─ workshop/
   └─ training/
```

## 手順

1. `git status --short`で変更を確認し、作業中の変更があれば保存・退避してから作業する。
2. 必要に応じて作業ブランチを作成する。例：`git switch -c release/v0.3.0`.
3. Unity **6000.6.9f1**でリポジトリルートを開き、パッケージ取得とAsset Importの完了を待つ。
4. `OfficeOnlineFinalCandidate.unity`を開き、Consoleにコンパイルエラーがないことを確認する。
5. `Tools → Virtual Office → Release v0.3 → Validate ACTIVE final scene (READ ONLY)`を実行する。
6. `File → Build Profiles`でWindows Profileと起動Sceneを確認し、更新時は関連する動作を再確認する。

## UnityのScene・生成コード整理について

| 資産 | v0.3.0時点の方針 | 理由 |
|---|---|---|
| `OfficeOnlineFinalCandidate.unity` | **起動対象**・保持 | v0.3-7の動作確認版 |
| `Scenes/Archive/OfficeOnlineRefined.unity` | 保持 | 切り戻し先・FinalCandidateの生成元 |
| `Scenes/Archive/OfficeOnline*.unity`（Refined以外） | 保持／配布時は原則不要 | 旧工程Scene。生成ツールやQAの参照元 |
| `OfficeStarter.unity` | 保持（研修オフライン教材） | 旧教材と初学者用 |
| `Polished/Generated` | **保持** | Final Scene内のMaterial、Prefab、Texture等が参照され得る |
| `Final/UI/OfficeV037HudReadable.uss` | **保持** | HUDの追加スタイル依存 |
| `Final/Runtime/OfficeV037HudReadability.cs` | **保持** | UIDocumentへアタッチされたComponent |
| `Final/Generated/OfficeV037FinalSettings.asset` | 保持 | 再調整・履歴再現用 |
| `*Installer.cs` / `*Finalizer.cs` | 当面保持・初心者編集禁止 | Sceneを再生成すると想定外の差分が出る |

## 特に注意する点

- **既存の`.meta`は変更・削除しない**。アセット移動はUnity Editor上で操作するか、GUID参照を点検する。
- 作業前に`git status --short`で既存変更を確認し、無関係な変更を上書きしないでください。
- READMEに記載された資料のリンク先は、リポジトリに存在するファイルと一致させてください。
- このリポジトリの手順はUnityのBuild Profileを自動変更しません。
