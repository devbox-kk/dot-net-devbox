using System;
using System.Collections.Generic;

namespace SimpleCalculator
{
    /// <summary>
    /// 人を表すクラス - オブジェクト指向プログラミングの基本概念を学習するため
    /// </summary>
    public class Person
    {
        // プライベートフィールド（カプセル化の例）
        private string _name;
        private int _age;
        private List<string> _hobbies;

        // プロパティ（カプセル化とデータ検証の例）
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("名前を空にすることはできません");
                }
                _name = value;
            }
        }

        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0 || value > 150)
                {
                    throw new ArgumentException("年齢は0から150の間で設定してください");
                }
                _age = value;
            }
        }

        public List<string> Hobbies
        {
            get { return new List<string>(_hobbies); } // 防御的コピー
        }

        // コンストラクタ
        public Person(string name, int age)
        {
            Name = name; // プロパティを使用して検証
            Age = age;   // プロパティを使用して検証
            _hobbies = new List<string>();
        }

        // メソッド
        public void AddHobby(string hobby)
        {
            if (string.IsNullOrWhiteSpace(hobby))
            {
                throw new ArgumentException("趣味を空にすることはできません");
            }

            if (!_hobbies.Contains(hobby))
            {
                _hobbies.Add(hobby);
                Console.WriteLine($"{Name}さんの趣味に「{hobby}」を追加しました");
            }
            else
            {
                Console.WriteLine($"「{hobby}」は既に趣味として登録されています");
            }
        }

        public void RemoveHobby(string hobby)
        {
            if (_hobbies.Remove(hobby))
            {
                Console.WriteLine($"{Name}さんの趣味から「{hobby}」を削除しました");
            }
            else
            {
                Console.WriteLine($"「{hobby}」は趣味として登録されていません");
            }
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"名前: {Name}");
            Console.WriteLine($"年齢: {Age}歳");
            Console.WriteLine($"趣味: {(Hobbies.Count > 0 ? string.Join(", ", Hobbies) : "なし")}");
        }

        public void HaveBirthday()
        {
            Age++;
            Console.WriteLine($"🎉 {Name}さん、お誕生日おめでとうございます！ 現在{Age}歳です。");
        }

        public bool IsAdult()
        {
            return Age >= 18;
        }

        public string GetAgeGroup()
        {
            return Age switch
            {
                < 13 => "子供",
                < 18 => "ティーンエイジャー",
                < 65 => "大人",
                _ => "シニア"
            };
        }

        // ToString()をオーバーライド
        public override string ToString()
        {
            return $"{Name} ({Age}歳)";
        }

        // Equals()をオーバーライド
        public override bool Equals(object? obj)
        {
            if (obj is Person other)
            {
                return Name == other.Name && Age == other.Age;
            }
            return false;
        }

        // GetHashCode()をオーバーライド
        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Age);
        }
    }

    /// <summary>
    /// Personクラスを継承した学生クラス（継承の例）
    /// </summary>
    public class Student : Person
    {
        public string School { get; set; }
        public string Major { get; set; }
        public double GPA { get; set; }

        public Student(string name, int age, string school, string major = "") 
            : base(name, age)
        {
            School = school;
            Major = major;
            GPA = 0.0;
        }

        public void Study(string subject)
        {
            Console.WriteLine($"{Name}さんは{subject}を勉強しています");
        }

        public void UpdateGPA(double newGPA)
        {
            if (newGPA < 0.0 || newGPA > 4.0)
            {
                throw new ArgumentException("GPAは0.0から4.0の間で設定してください");
            }
            GPA = newGPA;
            Console.WriteLine($"{Name}さんのGPAが{GPA:F2}に更新されました");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo(); // 親クラスのメソッドを呼び出し
            Console.WriteLine($"学校: {School}");
            Console.WriteLine($"専攻: {(string.IsNullOrEmpty(Major) ? "未定" : Major)}");
            Console.WriteLine($"GPA: {GPA:F2}");
        }
    }
}
