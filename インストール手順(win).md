# Windows 11 での .NET アプリケーション インストール手順

このガイドでは、Windows 11環境で.NET練習用アプリケーションを実行するための詳細な手順を説明します。

## 📋 事前準備

### システム要件
- **OS**: Windows 11 (64-bit)
- **RAM**: 最低 4GB（推奨 8GB以上）
- **ディスク容量**: 500MB以上の空き容量
- **管理者権限**: インストール時に必要

## 🛠️ 1. .NET SDK のインストール

### 方法1: Microsoft公式サイトからのダウンロード（推奨）

1. **公式サイトにアクセス**
   - Webブラウザで [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) を開く

2. **.NET 8.0 SDKをダウンロード**
   - 「Download .NET」ボタンをクリック
   - 「.NET 8.0」タブを選択
   - 「SDK」セクションで「Windows」の「x64」をクリック
   - `dotnet-sdk-8.0.xxx-win-x64.exe` ファイルがダウンロードされます

3. **インストーラーを実行**
   ```
   ダウンロードフォルダ → dotnet-sdk-8.0.xxx-win-x64.exe をダブルクリック
   ```
   
4. **インストールウィザードに従って進行**
   - 「Install」ボタンをクリック
   - ライセンス条項に同意
   - インストール先はデフォルトのまま（通常：`C:\Program Files\dotnet\`）
   - 「Install」をクリックして開始

5. **インストール完了の確認**
   - 「Close」ボタンでウィザードを終了

### 方法2: パッケージマネージャー（Chocolatey）を使用

1. **PowerShellを管理者として実行**
   ```
   Windows キー → "PowerShell" と入力 → 
   "Windows PowerShell" を右クリック → "管理者として実行"
   ```

2. **Chocolateyをインストール（未インストールの場合）**
   ```powershell
   Set-ExecutionPolicy Bypass -Scope Process -Force; [System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072; iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))
   ```

3. **.NET SDKをインストール**
   ```powershell
   choco install dotnet-sdk
   ```

## 🔧 2. インストールの確認

1. **コマンドプロンプトまたはPowerShellを開く**
   ```
   Windows キー + R → "cmd" と入力 → Enter
   または
   Windows キー + X → "Windows PowerShell"
   ```

2. **.NETのバージョンを確認**
   ```cmd
   dotnet --version
   ```
   
   正常にインストールされていれば、以下のような出力が表示されます：
   ```
   8.0.407
   ```

3. **インストール情報の詳細確認**
   ```cmd
   dotnet --info
   ```

## 📂 3. Git のインストール（ソースコード取得用）

### 方法1: Git for Windows（推奨）

1. **Git for Windows をダウンロード**
   - [https://git-scm.com/download/win](https://git-scm.com/download/win) にアクセス
   - 「Download for Windows」をクリック

2. **インストーラーを実行**
   - ダウンロードした `Git-x.xx.x-64-bit.exe` を実行
   - インストールオプションはデフォルトのまま進行

3. **インストール確認**
   ```cmd
   git --version
   ```

## 📥 4. プロジェクトのダウンロードと実行

### GitHub からのクローン（推奨）

1. **作業フォルダを作成**
   ```cmd
   mkdir C:\Projects
   cd C:\Projects
   ```

2. **リポジトリをクローン**
   ```cmd
   git clone https://github.com/[ユーザー名]/dot-net-devbox.git
   cd dot-net-devbox
   ```

### ZIP ファイルでのダウンロード

1. **GitHubページからZIPをダウンロード**
   - リポジトリページで「Code」→「Download ZIP」
   - ダウンロードしたZIPファイルを任意のフォルダに展開

2. **展開したフォルダに移動**
   ```cmd
   cd C:\path\to\extracted\dot-net-devbox
   ```

## 🚀 5. アプリケーションの実行

1. **プロジェクトフォルダに移動**
   ```cmd
   cd SimpleCalculator
   ```

2. **プロジェクトをビルド**
   ```cmd
   dotnet build
   ```

3. **アプリケーションを実行**
   ```cmd
   dotnet run
   ```

4. **アプリケーションの動作確認**
   
   実行すると以下のメニューが表示されます：
   ```
   === .NET 練習用アプリケーション ===
   学習したい内容を選択してください:
   1. 対話型計算機
   2. クラス機能のデモンストレーション
   3. 終了
   選択 (1-3):
   ```

## 🔧 6. 開発環境のセットアップ（オプション）

### Visual Studio Community（推奨）

1. **Visual Studio Community をダウンロード**
   - [https://visualstudio.microsoft.com/vs/community/](https://visualstudio.microsoft.com/vs/community/) にアクセス
   - 「無料でダウンロードする」をクリック

2. **インストーラーでワークロードを選択**
   - 「.NET デスクトップ開発」にチェック
   - 「ASP.NET と Web 開発」にチェック（オプション）

### Visual Studio Code（軽量版）

1. **VS Codeをダウンロード**
   - [https://code.visualstudio.com/](https://code.visualstudio.com/) にアクセス
   - 「Download for Windows」をクリック

2. **C# 拡張機能をインストール**
   - VS Codeを起動
   - 拡張機能タブ（Ctrl+Shift+X）
   - 「C#」で検索してインストール

## 🐛 トラブルシューティング

### よくある問題と解決方法

#### 1. "dotnet コマンドが認識されません"

**原因**: 環境変数PATHに.NETのパスが設定されていない

**解決方法**:
1. システムを再起動
2. 手動でPATHを設定：
   ```
   コントロールパネル → システム → システムの詳細設定 → 環境変数
   システム環境変数の「Path」を編集
   「C:\Program Files\dotnet\」を追加
   ```

#### 2. "アクセス許可が拒否されました" エラー

**原因**: 管理者権限が不足している

**解決方法**:
- コマンドプロンプトを「管理者として実行」で開く
- または、ユーザーフォルダ内で作業する

#### 3. ビルドエラー：復元に失敗

**解決方法**:
```cmd
dotnet clean
dotnet restore
dotnet build
```

#### 4. ポート番号の競合（Web アプリの場合）

**解決方法**:
```cmd
dotnet run --urls="https://localhost:5001;http://localhost:5000"
```

### ファイアウォール設定

開発用サーバーを実行する際、Windows Defenderファイアウォールの警告が表示される場合：
1. 「アクセスを許可する」をクリック
2. または、手動でファイアウォール例外を追加

## 📁 ファイル構造の確認

正常にセットアップされると、以下の構造になります：

```
C:\Projects\dot-net-devbox\
├── README.md
├── インストール手順(win).md
└── SimpleCalculator\
    ├── Program.cs
    ├── MathUtils.cs
    ├── Person.cs
    ├── Demo.cs
    ├── SimpleCalculator.csproj
    ├── bin\
    └── obj\
```

## 🎯 次のステップ

1. **基本的な使い方**
   - アプリケーションを実行して各機能を試す
   - README.mdの練習課題に挑戦

2. **コードの編集**
   - Visual StudioやVS Codeでコードを開く
   - 新しい機能を追加してみる

3. **デバッグ**
   - ブレークポイントを設定してデバッグ実行
   - ステップ実行でコードの動作を確認

## 📞 サポート

問題が解決しない場合：
1. [.NET 公式ドキュメント](https://docs.microsoft.com/ja-jp/dotnet/)
2. [Stack Overflow (.NET タグ)](https://stackoverflow.com/questions/tagged/.net)
3. [GitHub Issues](https://github.com/[ユーザー名]/dot-net-devbox/issues)

---

**Happy Coding on Windows 11! 🚀**
