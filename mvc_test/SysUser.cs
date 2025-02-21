//using System;  //引入System命名空间，引入后就能使用对应的方法和变量

////普通类型
//string s = "";
//string? snull = null;
//int i = 1;
//int? inull = null;
//bool b = false;
//bool? bnull = null;

//string[] strArray = new string[10];
////引用类型，不用释放
//test testClass1 = new test();


////改变副本
//List<string> stringList = new List<string>();
//stringList.Add("1");
//stringList.Add("2");
//for (int j = 0; j < stringList.Count; j++)
//{
//    stringList[j] = "3";
//}
////输出1，说明改变的是副本
//Console.WriteLine(stringList[0]);

////改变引用
//List<test> testList = new List<test>();
//testList.Add(new test() { str = "1", ii = 1});
//testList.Add(new test() { str = "2", ii = 1 });
//foreach (var e in testList)
//{ 
//    e.str = "111";
//}
////输出111，说明改变的是引用
//Console.WriteLine(testList[0].str);

////lambda写法
//var test111 = testList.Where(it => it.str == "111").ToList();
//var test222 = testList.Where(e => e.str=="111").Select(it => it.ii).ToList();

////类型间转换
//string s1 = "1";
//try
//{
//    int.Parse(s1);
//}
//catch
//{ 

//}

//if (int.TryParse(s1, out int result))
//{
//    int n = result;
//}

//int iii = 2;
//double e22 = 2.0;
//e22.ToString();
//string s2 = iii.ToString();

////Json

////非静态类,需要实例化
//test testClass = new test();
//var testClass2 = new test(); //var可以自动推断类型

////静态类里面只允许有静态变量
//globalClass.t = "1";
////globalClass.tt = "1";
////globalClass gc = new globalClass();

////捕获异常写法
//try
//{

//}
//catch 
//{ 

//}

////静态类,全局变量
//static class globalClass
//{
//    public static string t = "";
//    private static int tt = 1;
//}


//public class testSub
//{
//    public string ii;
//}

////非静态类
//class test
//{
//    public test()
//    { 
//        string str = "1";
//    }
//    public string str;  //字段/成员变量
//    public int ii; //字段
//    public double dd { get; set; } //属性
//    public testSub t; //类作字段
//    public List<testSub> tt; //类作字段

//    public void method()
//    { 
        
//    }

//    public int method1(int i)
//    {
//        return 1;
//    }

//    public int method2(int i,out int ii)
//    {
//        ii = 1;
//        return 1;
//    }

//    //refence
//    public int method3(int i, ref int ii)
//    {
//        ii = 1;
//        return 1;
//    }
//}

