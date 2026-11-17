# 07. Git運用：いつコミットするか／何を残すか

## 結論：今が1回目のコミットのタイミング

最短セットアップ7を完了していれば、「オフィス生成済み・Playで歩ける・個人シーンをSave As済み」というチェックポイントにいる。Copilotで大きな改造をする前に、**正常動作したオリジナル状態**を保存する。

| コミット | 作業 | 確認条件 | 例 |
| --- | --- | --- | --- |
| 1: ベースライン | Builder生成、Playの動作確認 | Console赤エラー0、WASD移動 | `chore: initialize virtual office starter` |
| 2: 改造① | デスク4→6台 | 再生成後に6台、通行可能 | `feat: add two office desks` |
| 3: 改造② | 壁や椅子の色・受付 | Scene/Materialを保存、Play正常 | `feat: customize office interior` |
| 4: 教材完成 | 説明資料・演習資料・配布手順 | 他PCでclone→Play確認 | `docs: prepare workshop handouts` |

社内でコミットに課題番号が必須の場合は、上記の前に `PJ-123` 等の実際の課題番号を加える。架空の課題番号を使わない。

## 0. Git操作前の注意

- Unity Editorの**Playを停止**し、`File > Save` でScene変更を保存する。
- Gitのルートは `Assets/` の内側でなく **Unityプロジェクトの直下**（`Assets/`, `Packages/`, `ProjectSettings/` が並ぶ階層）。
- `Library/` は**絶対にGitに追加しない**。大容量の自動生成キャッシュで、別PCでも再構築される。
- **前回の最短セットアップ3で `Assets` と `.github` だけをコピーした場合、`.gitignore` は未配置の可能性がある。** 同梱の `.gitignore.example` をルートに `.gitignore` として配置する。
- Unityの`*.meta`を残す。アセット参照に使うGUIDの一部なので、削除や除外でシーン参照が壊れる恐れがある。
- Unityで `Edit > Project Settings > Version Control` が `Visible Meta Files`、`Project Settings > Editor > Asset Serialization` が `Force Text` であることを確認する。Unityのバージョンによって設定項目の位置や既定値が異なる。

## 1. 初回コミット（まだリポジトリ化していない場合）

VS Codeの「ターミナル > 新しいターミナル」でプロジェクト直下から実行。

```bash
git init
git branch -M main
git status --short
```

> すでにGit管理済みなら上記の初期化・ブランチ名変更は飛ばす。会社がGitFlowを求める場合は `main` を無理に `develop` に置き換えず、既定運用に合わせる。

旧スターターZIPの `.gitignore` をルートに置いてから、次を確認。

```bash
git status --short
git check-ignore -v Library/
```

`git check-ignore` の一例で `Library/Temp` が存在しない場合は未検出でも問題ない。重要なのは `git status` に巨大な `Library/` や `Temp/` が現れないこと。

### 推奨するGit管理対象

- `Assets/`（C#、`.unity` Scene、`.mat` Material、対応する `.meta`）
- `Packages/`（`manifest.json` と `packages-lock.json` など。実際に存在するもの）
- `ProjectSettings/`（`ProjectVersion.txt` を含む）
- `.github/`、`.gitignore`、`README.md`、`docs/`

### 除外対象

- `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Build/`, `Builds/`、IDEの一時ファイル
- ライセンス認証情報、アクセストークン、顧客の機密アセット、個人情報

## 2. ステージング内容を確認してコミット

```bash
git add Assets Packages ProjectSettings .github .gitignore
# プロジェクトのルートに置いた説明資料も追加
# git add README.md docs
git status --short
```

手順7で作成した `Assets/VirtualOffice/Scenes/Office_YourName.unity` とその `.meta` がステージングされていた場合、**共通ベースに含めない**なら次のように外す（`Office_YourName` は実ファイル名に変更）。

```bash
git restore --staged -- Assets/VirtualOffice/Scenes/Office_YourName.unity
git restore --staged -- Assets/VirtualOffice/Scenes/Office_YourName.unity.meta
```

該当ファイルが存在しない場合、その行は実行不要。`git status --short` で staged（A / Mなど）を確認する。

```bash
git diff --cached --stat
git commit -m "chore: initialize virtual office starter"
git status
```

**注意：** `git status` で個人シーンが untracked と表示されても、共通ベースを意図的にステージングしていなければ初回コミットは問題なく作れる。なお「working tree clean」にはならない場合がある。

## 3. 演習用ブランチ

一人の場合も以下のように分けると、改造の差分が比較しやすい。

```bash
git switch -c workshop/desk-addition
```

- 共通ベース：`main`（あるいは会社が指定する `develop`）
- 個人演習：`workshop/<識別子>-<課題>`（社内の命名規約があれば優先）
- 共通の `OfficeStarter.unity` を同じブランチに同時修正しない。
- 最初の演習は**Builderコードの変更中心**とし、シーンのGit競合を減らす。

## 4. コミット前チェック

1. Playモードを停止。
2. VS Codeの差分レビュー：依頼外のパッケージ追加や大量変更がない。
3. Unity Consoleに赤いコンパイルエラーなし。
4. Builder変更の場合、`Tools > Virtual Office > Build Starter Office` を必要に応じて再実行（**OfficeStarter.unityを上書き**）。
5. シーンは `File > Save` で保存。PlayでWASD/マウス確認。
6. `git diff --stat`、`git status --short`で対象確認。
7. 小さな単位で `git add <対象>` → `git commit -m "feat: ..."`。

`OfficeStarter.unity` の再生成結果（シーン）が共有成果物なら、Builderコードと**シーンを同じコミットに含める**。`M_*.mat` の変更がある場合はMaterialと `.meta` も同様。

## 5. 戻すときの安全なやり方

- 変更差分を閲覧：`git diff`
- 特定コミットの内容を見る：`git show <コミットID> --stat`
- 改造前の状態を確認したい場合：別の作業ディレクトリに `git clone` するか、コミット済みのブランチに切り替える。
- **未コミット変更を破棄する `git reset --hard` / `git clean -fd` は初学者には推奨しない**。消す前にコミットまたはバックアップを取る。
- Copilotでエラーになったら、まずdiffを見て、影響ファイルを限定して修正する。

## 6. GitHubへの共有

会社が承認した**非公開リポジトリ**を作成し、必要なら remote を登録して pushする。Unityのプロジェクトファイルに顧客情報や有料素材が含まれていないことを確認。個人用シーンをマージしない方針も共有する。

```bash
# GitHubで空の非公開リポジトリを作成した後（URLは実際のものに置換）
git remote add origin <approved-repository-url>
git push -u origin main
```

`<approved-repository-url>` は説明用の置き換え文字列であり、そのままコマンドとして実行しない。社内のGitFlow/保護ルールがある場合は従う。
