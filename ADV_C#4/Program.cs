using ADV_C_4.Dictionary;
using ADV_C_4.HashSet;
using ADV_C_4.HashTable;
using ADV_C_4.SortedDictionary;
using ADV_C_4.SortedSet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ADV_C_4
{
    internal class Program
    {
        static void Main(string[] args)
        {




            #region HashTable-Non-Generic Collection

            // Hashtable phonenote = new Hashtable();

           Hashtable ht = new Hashtable();
            #region ADD
            ////1.ADD(key,valye)
            //phonenote.Add("Mohamed", 123);
            //phonenote.Add("mona", 900);
            //// key مينفعش ندخل نفس ال
            ////phonenote.Add("mona", 90011);//invaled
            ////2.constracthion
            //Hashtable phonenote1 = new Hashtable()
            //{
            //    ["Mona"] = 123,
            //    ["Salma"]=456,
            //    ["Amr"]=789,
            //};
            ////طب انا برضو عايز اتاكد قبل ما اضيف 
            ////ContainsKey==.>بتشوف هو اصلا عندنا و اللي لا
            //if (!phonenote.ContainsKey("hassan"))
            //    phonenote.Add("hassan", 951);


            //// طب ممكن تدخل اصلا قيم بس اخنلاف بس في حروب كبيره او صغيره 

            //phonenote.Add("Mona", 900);

            //phonenote1.Add("amr", 1523);
            ////طب انا عايز برضو اتاكد 
            ////3.indxer
            //phonenote["aly"] = 156;
            ////دي مش موجود ايه اللي هيحصل هيضاف ليا عادي 



            #endregion

            #region iteration
            ////foreach ==>object
            //foreach (object item in phonenote)
            //       Console.WriteLine(item);
            ////foreach==>DictionaryEntry
            ////DictionaryEntry-->(key,valye)
            //Console.WriteLine(new string('=', 45));
            //foreach(DictionaryEntry entry in phonenote1)
            //    Console.WriteLine(entry);
            //Console.WriteLine(new string('=', 45));
            ////key ممكن اطبع ال 
            //foreach(string item in phonenote.Keys)
            //    Console.WriteLine(item);
            ////valye ممكن اطبع ال 
            //foreach (int item in phonenote1.Values)
            //    Console.WriteLine(item);




            #endregion

            #region indxer
            //Console.WriteLine(phonenote["Salma"]);//get

            //phonenote["Salma"] = 1000;
            //Console.WriteLine(phonenote["Salma"]);//get

            //phonenote["Mariam"] = 600;

            //foreach (DictionaryEntry item in phonenote)

            //	Console.WriteLine(item); 
            #endregion

            #region OrdinalIgnoreCase

            //Key بص بقا انا عارف ان 
            //key==>ueqneic
            //مش بيتكرر اصلا حالص 
            //علشان كده لازم اتاكد من حروف كبيره و الصغيره

            //Hashtable phonenoteOrdinalIgnoreCase = new Hashtable(new StringEqualityComparer())
            //{
            //    ["Mona"] = 123,
            //    ["Salma"]=456,
            //    ["Amr"]=789,

            //};

            // phonenoteOrdinalIgnoreCase.Add("amr", 459);
            //كده غلط و مش صح 


            #endregion


            #region HashTable-Non-Generic Collection

            //// 1) إنشاء Hashtable
            //Hashtable ht = new Hashtable();

            //// 2) إضافة عناصر (key: object, value: object)
            //ht.Add("id", 1001);
            //ht.Add("name", "Mohamed");
            //ht.Add("isStudent", true);
            //ht.Add(42, "forty two"); // مفاتيح وقيم من أي نوع (لكن يؤدي إلى boxing/unboxing للـ value types)

            //// 3) الوصول للقيمة عن طريق المفتاح
            //Console.WriteLine($"name = {ht["name"]}"); // Mohamed

            //// 4) تحديث قيمة لمفتاح موجود
            //ht["name"] = "Mohamed Hassan";
            //Console.WriteLine($"updated name = {ht["name"]}");

            //// 5) التحقق من وجود مفتاح أو قيمة
            //bool hasKey = ht.ContainsKey("id");       // true
            //bool hasValue = ht.ContainsValue(true);   // true
            //Console.WriteLine($"hasKey(id)={hasKey}, hasValue(true)={hasValue}");

            //// 6) إزالة عنصر
            //ht.Remove(42);

            //// 7) عدد العناصر
            //Console.WriteLine($"Count = {ht.Count}");

            //// 8) التكرار (باستخدام DictionaryEntry)
            //foreach (DictionaryEntry entry in ht)
            //{
            //    Console.WriteLine($"Key = {entry.Key}, Value = {entry.Value}");
            //}

            //// 9) الحصول على المفاتيح أو القيم كـ ICollection
            //ICollection keys = ht.Keys;
            //ICollection values = ht.Values;

            //Console.WriteLine("Keys:");
            //foreach (var k in keys) Console.WriteLine(k);

            //Console.WriteLine("Values:");
            //foreach (var v in values) Console.WriteLine(v);

            //// 10) نسخ إلى مصفوفة
            //object[] arr = new object[ht.Count];
            //ht.Keys.CopyTo(arr, 0); // نسخ المفاتيح إلى مصفوفة
            //Console.WriteLine("Keys copied to array:");
            //foreach (var a in arr) Console.WriteLine(a);

            //// 11) عمل Hashtable مزامن (thread-safe wrapper)
            //Hashtable sync = Hashtable.Synchronized(ht);
            //// الآن 'sync' يمكن الوصول إليها من عدة threads بأمان نسبي (لكن قد تحتاج مزيداً من الحذر لمجموع عمليات مركبة)

            //// 12) مسح الكل
            //ht.Clear();
            //Console.WriteLine($"After Clear Count = {ht.Count}");

            #endregion






            #endregion


            #region Generic -Dictionary <Tkey,Tvalue>


            #region Generic - Dictionary<TKey, TValue> (All Constructors)

            /**********************************************************************
             * 🧠 Dictionary<TKey, TValue> Constructors (Overloading)
             * 
             * الصيغة العامة:
             *     new Dictionary<TKey, TValue>();
             *     new Dictionary<TKey, TValue>(int capacity);
             *     new Dictionary<TKey, TValue>(IEqualityComparer<TKey> comparer);
             *     new Dictionary<TKey, TValue>(int capacity, IEqualityComparer<TKey> comparer);
             *     new Dictionary<TKey, TValue>(IDictionary<TKey, TValue> dictionary);
             *     new Dictionary<TKey, TValue>(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer);
             * 
             * كل واحدة ليها استخدام خاص حسب احتياجك 👇
             **********************************************************************/


            /**********************************************************************
             * 1️⃣ Constructor افتراضي (Default Constructor)
             **********************************************************************/
           Dictionary<int, string> dict1 = new Dictionary<int, string>();

            /*
                👉 ينشئ Dictionary فاضية بدون أي عناصر.
                👉 السعة (Capacity) بتزيد تلقائيًا لما تضيف عناصر.
                👉 النوع (int, string) هو نوع المفتاح والقيمة.
                🔸 مناسب للاستخدام العادي.
            */


            /**********************************************************************
             * 2️⃣ Constructor مع Capacity
             **********************************************************************/
            Dictionary<int, string> dict2 = new Dictionary<int, string>(capacity: 100);

            /*
                👉 capacity: عدد العناصر المتوقع تخزينها.
                👉 الهدف: تحسين الأداء وتجنب عمليات إعادة تخصيص الذاكرة (Rehashing).
                ✅ مفيد لما تعرف تقريبًا عدد العناصر اللي هتضيفها.
            */


            /**********************************************************************
             * 3️⃣ Constructor مع Comparer (لمقارنة المفاتيح)
             **********************************************************************/
            Dictionary<string, string> dict3 =
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            /*
                👉 comparer: كائن بيحدد طريقة مقارنة المفاتيح.
                👉 StringComparer.OrdinalIgnoreCase:
                    - يجعل القاموس غير حساس لحالة الأحرف (case-insensitive).
                ✅ مفيد جدًا مع المفاتيح النصية.
                مثال:
                    dict3.Add("Name", "Mohamed");
                    dict3.ContainsKey("name") → True ✅
            */


            /**********************************************************************
             * 4️⃣ Constructor مع Capacity + Comparer معًا
             **********************************************************************/
            Dictionary<string, string> dict4 =
                new Dictionary<string, string>(capacity: 50, comparer: StringComparer.OrdinalIgnoreCase);

            /*
                👉 يجمع بين ميزة السعة المحددة والمقارنة المخصصة.
                ✅ مفيد في التطبيقات اللي فيها حجم معروف ومفاتيح نصية.
            */


            /**********************************************************************
             * 5️⃣ Constructor من Dictionary موجودة (Copy Constructor)
             **********************************************************************/
            var baseDict = new Dictionary<int, string>()
            {
                { 1, "Mohamed" },
                { 2, "Ali" },
                { 3, "Sara" }
            };

            Dictionary<int, string> dict5 = new Dictionary<int, string>(baseDict);

            /*
                👉 ينشئ نسخة جديدة من Dictionary موجودة.
                👉 العناصر تُنسخ بالكامل (لكن المفاتيح والقيم نفس المرجع لو كانت reference types).
                ✅ مفيد لو عايز تعمل نسخة مستقلة.
            */


            /**********************************************************************
             * 6️⃣ Constructor من Dictionary + Comparer
             **********************************************************************/
            Dictionary<string, string> baseCountries = new Dictionary<string, string>()
            {
                ["EG"] = "Egypt",
                ["US"] = "United States"
            };

            Dictionary<string, string> dict6 =
                new Dictionary<string, string>(baseCountries, StringComparer.OrdinalIgnoreCase);

            /*
                👉 ينشئ نسخة جديدة من Dictionary موجودة
                👉 ويطبق عليها Comparer جديد في نفس الوقت.
                ✅ مفيد لو عايز تعمل نسخة case-insensitive من Dictionary أصلية.
            */


            /**********************************************************************
             * 💡 ملاحظات إضافية:
             **********************************************************************
             - كل Dictionary بتبدأ بسعة مبدئية (initial capacity).
             - لما تزيد العناصر عن السعة → بتتضاعف تلقائيًا.
             - Comparer بيأثر على طريقة المقارنة بين المفاتيح.
             - المفاتيح لازم تكون فريدة وفقًا لطريقة المقارنة المستخدمة.
             **********************************************************************/

            #endregion

            #region Dictionary De
            /**********************************************************************
            * 🧩 استخدام عملي
            **********************************************************************/

            //var students = new SortedList<int, string>()
            //{
            //    { 1003, "Ahmed" },
            //    { 1001, "Mohamed" },
            //    { 1002, "Omar" }
            //};

            //Console.WriteLine("📘 SortedList Example:");
            //foreach (var item in students)
            //    Console.WriteLine($"Key = {item.Key}, Value = {item.Value}");
            /*
                النتيجة:
                Key = 1001, Value = Mohamed
                Key = 1002, Value = Omar
                Key = 1003, Value = Ahmed
            */



            /**********************************************************************
             * 🔍 أهم الخصائص (Properties)
             **********************************************************************
             * - Count        → عدد العناصر.
             * - Keys         → مجموعة المفاتيح مرتبة.
             * - Values       → مجموعة القيم حسب ترتيب المفاتيح.
             * - Capacity     → السعة الحالية.
             * - Comparer     → الكائن المستخدم لمقارنة المفاتيح.
             ***********************************************************************/
            //Console.WriteLine($"\n namber : {students.Count}");
            //Console.WriteLine($"Farist kaye : {students.Keys[0]}");
            //Console.WriteLine($"farst values : {students.Values[0]}");



            /**********************************************************************
             * 🔧 أهم الدوال (Methods)
             **********************************************************************
             * Add(TKey key, TValue value)         → إضافة عنصر جديد.
             * Remove(TKey key)                    → حذف عنصر حسب المفتاح.
             * ContainsKey(TKey key)               → يتحقق من وجود المفتاح.
             * ContainsValue(TValue value)         → يتحقق من وجود القيمة.
             * IndexOfKey(TKey key)                → إرجاع index المفتاح.
             * IndexOfValue(TValue value)          → إرجاع index القيمة.
             * Clear()                             → مسح جميع العناصر.
             **********************************************************************/


            #endregion

            #region Generic - Dictionary<TKey, TValue>

            ///************************************************************
            // * 1️⃣ تعريف الـ Dictionary (Generic Collection)
            // ************************************************************/

            //// الصيغة العامة:
            //// Dictionary<TKey, TValue> name = new Dictionary<TKey, TValue>();

            //// ✅ مثال عملي:
            //Dictionary<int, string> students = new Dictionary<int, string>();

            //*
            //    👉 Dictionary : نوع الـ Collection (تخزن بيانات على شكل (مفتاح → قيمة))
            //    👉 <int, string> : نوع المفتاح (int) ونوع القيمة (string)
            //    👉 students : Dictionary اسم الـ 
            //    👉 new Dictionary<int, string>() : إنشاء كائن جديد في الذاكرة
            //*/


            ///************************************************************
            // * 2️⃣ إضافة عناصر باستخدام Add()
            // ************************************************************/
            //students.Add(1, "Mohamed");
            //students.Add(2, "Ali");
            //students.Add(3, "Sara");

            ///*
            //    👉 .Add(key, value)
            //       - key = المفتاح الفريد (لا يتكرر)
            //       - value = القيمة المرتبطة بالمفتاح
            //*/


            ///************************************************************
            // * 3️⃣ الوصول إلى القيم باستخدام المفتاح
            // ************************************************************/
            //Console.WriteLine($"Student with ID 1 = {students[1]}");

            ///*
            //    👉 students[1]
            //       - الوصول إلى القيمة اللي المفتاح بتاعها = 1
            //       ⚠️ لو المفتاح مش موجود → يحصل خطأ (KeyNotFoundException)
            //*/


            ///************************************************************
            // * 4️⃣ تعديل قيمة لمفتاح موجود
            // ************************************************************/
            //students[2] = "Omar";
            ////ممكن نضيف قيمه مكنتش موجود عادي 
            //students[9] = "hassan";
            ////مش موجوده هتتضاف 

            ///*
            //    👉 students[2] = "Omar";
            //       - لو المفتاح 2 موجود → يحدث تعديل على القيمة القديمة.
            //       - لو المفتاح مش موجود → بيضيف مفتاح جديد.
            //*/


            ///************************************************************
            // * 5️⃣ التحقق من وجود مفتاح أو قيمة
            // ************************************************************/
            //bool hasKey = students.ContainsKey(3);        // ✅ True
            //bool hasValue = students.ContainsValue("Sara"); // ✅ True
            //Console.WriteLine($"ContainsKey(3)={hasKey}, ContainsValue('Sara')={hasValue}");

            ///*
            //    👉 .ContainsKey(key)     → هل المفتاح موجود؟
            //    👉 .ContainsValue(value) → هل القيمة موجودة؟
            //    ✅ النتيجة: True أو False
            //*/


            ///************************************************************
            // * 6️⃣ الوصول الآمن باستخدام TryGetValue()
            // ************************************************************/
            //if (students.TryGetValue(4, out string? name))
            //    Console.WriteLine($"Student ID 4 = {name}");
            //else
            //    Console.WriteLine("Key 4 not found!");

            ///*
            //    👉 TryGetValue(key, out variable)
            //       - يبحث عن المفتاح.
            //       - لو موجود → يخزن القيمة في المتغير ويُرجع True.
            //       - لو مش موجود → يُرجع False بدون أي خطأ.
            //*/


            ///************************************************************
            // * 7️⃣ حذف عنصر
            // ************************************************************/
            //students.Remove(3);

            ///*
            //    👉 .Remove(key)
            //       - يحذف العنصر اللي مفتاحه = key.
            //       - لو المفتاح مش موجود → مفيش خطأ بيحصل.
            //*/


            ///************************************************************
            // * 8️⃣ عدد العناصر
            // ************************************************************/
            //Console.WriteLine($"Count = {students.Count}");

            ///*
            //    👉 .Count
            //       - عدد الأزواج (Key → Value) الموجودة في الـ Dictionary
            //*/


            ///************************************************************
            // * 9️⃣ التكرار على كل العناصر (foreach)
            // ************************************************************/
            //foreach (KeyValuePair<int, string> student in students)
            //{
            //    Console.WriteLine($"Key = {student.Key}, Value = {student.Value}");
            //}

            ///*
            //    👉 KeyValuePair<TKey, TValue>
            //       - نوع يمثل عنصر واحد داخل الـ Dictionary.
            //       - student.Key  → المفتاح
            //       - student.Value → القيمة
            //*/


            ///************************************************************
            // * 🔟 عرض المفاتيح والقيم بشكل منفصل
            // ************************************************************/
            //Console.WriteLine("Keys:");
            //foreach (int key in students.Keys)
            //    Console.WriteLine(key);

            //Console.WriteLine("Values:");
            //foreach (string value in students.Values)
            //    Console.WriteLine(value);

            ///*
            //    👉 .Keys   → ترجع جميع المفاتيح
            //    👉 .Values → ترجع جميع القيم
            //*/


            ///************************************************************
            // * 1️⃣1️⃣ إنشاء Dictionary باستخدام Object Initializer
            // ************************************************************/
            //var countries = new Dictionary<string, string>()
            //{
            //    ["EG"] = "Egypt",
            //    ["SA"] = "Saudi Arabia",
            //    ["US"] = "United States"
            //};

            //Console.WriteLine($"Country code 'EG' = {countries["EG"]}");

            ///*
            //    👉 طريقة مختصرة لإنشاء Dictionary وتعبئتها في نفس السطر.
            //    👉 ["EG"] = "Egypt"  → المفتاح "EG" والقيمة "Egypt"
            //*/


            ///************************************************************
            // * 1️⃣2️⃣ نسخ Dictionary إلى واحدة جديدة
            // ************************************************************/
            //var copy = new Dictionary<int, string>(students);
            //Console.WriteLine($"Copied Count = {copy.Count}");

            ///*
            //    👉 new Dictionary<int,string>(students)
            //       - ينشئ نسخة جديدة فيها نفس العناصر.
            //*/


            ///************************************************************
            // * 1️⃣3️⃣ مسح كل العناصر
            // ************************************************************/
            //students.Clear();
            //Console.WriteLine($"After Clear Count = {students.Count}");

            ///*
            //    👉 .Clear()
            //       - يحذف جميع العناصر من الـ Dictionary.
            //*/

            //#endregion

            ////KeyValuePair<string, int>[] array =
            ////{
            ////    new KeyValuePair<string, int>("Mona", 1111),
            ////    new KeyValuePair<string, int>("Salma", 2222)
            ////}
            ////;

            ////Dictionary<string, int> phonenote = new Dictionary<string, int>(array, new Dictionary.StringEqualityComparer());
            //////علشان اتاكد من الداتا اللي جي
            //////phonenote.Add("mona", 11110);// erro;

            #region EX2
            ////Console.WriteLine(new string('=', 50));
            ////Employee employee01 = new Employee(10, "mariam", 5000);
            ////Employee employee02 = new Employee(20, "omar", 7000);
            ////Employee employee03 = new Employee(30, "aya", 9000);

            ////Dictionary<Employee, string> empl = new()
            ////{
            ////    [employee01] = "1st",
            ////    [employee02] = "2nd",
            ////    [employee03] = "3rd"
            ////};

            ////foreach (KeyValuePair<Employee, string> kvp in empl)
            ////    Console.WriteLine(kvp);
            ///////بص بقا انا لمي اجي ادخل داتا مش هتدخل علشان انا عملت اوفر لودنج علي 
            /////GetHashCode وEquals
            /////فا هما لمي ندخل نفس الداتا متقول ان دول 
            /////ref 
            /////فا عادي اصلا 
            //// Employee employee04 = new Employee(30, "aya", 9000);// غلط


            #endregion

            #endregion

            #endregion


            #region Sorted Dictionary <Tkey,Tvalue> -Generic Collection


            /*
            🔹 تعريف:
             SortedDictionary<TKey, TValue> هي مجموعة (Collection)
             بتخزن بيانات في شكل (Key - Value) زي Dictionary العادية،
              ولكن بترتب العناصر تلقائيًا حسب الـ Key.


             🔹 الفرق عن Dictionary العادية:
              - Dictionary<TKey, TValue> → غير مرتبة.
              - SortedDictionary<TKey, TValue> → مرتبة تلقائيًا حسب المفاتيح (Keys).


               🔹 من الناحية التقنية:
               بتستخدم شجرة بحث ثنائية متوازنة (Self-Balancing Binary Search Tree)
                من نوع Red-Black Tree لتخزين وترتيب العناصر.

              */


            /*
                🔹 أهم النقاط (Key Points of SortedDictionary):

                1️⃣ Sorted by Key:
                    - بترتب المفاتيح تصاعديًا بشكل تلقائي.
                    - تقدر تحدد ترتيب مخصص باستخدام IComparer.

                2️⃣ Efficient Lookup:
                    - عمليات البحث والإضافة والحذف كلها في O(log n) وقت.
                    - أسرع من Dictionary في حالة البيانات اللي بتحتاج ترتيب مستمر.

                ✅ تُستخدم عندما:
                    - تحتاج المفاتيح تكون مرتبة دائمًا.
                    - بتعمل عمليات على نطاق من المفاتيح (Range Queries).
            */


            #region SortedDictionary<TKey, TValue> - Generic Collection (تفصيلي)

            /*
            =====================================================================
            🔷 ما هي SortedDictionary<TKey, TValue> ؟
            =====================================================================
            ▪️ هي مجموعة (Collection) عامة من النوع Generic Collection.
            ▪️ بتخزن البيانات في صورة (Key - Value).
            ▪️ لكنها **بخلاف Dictionary العادية**، فهي **ترتب العناصر تلقائيًا** حسب الـ Key.

            📘 التعريف:
                SortedDictionary<TKey, TValue> عبارة عن:
                - قاموس (Dictionary) مرتب.
                - يتم ترتيب العناصر داخليًا باستخدام هيكل بيانات يسمى
                  "Red-Black Tree" (شجرة بحث ثنائية متوازنة).
                - هذا يجعل عمليات الإضافة والبحث والحذف فعالة جدًا.

            📗 Namespace: System.Collections.Generic
            📙 Assembly: mscorlib.dll
            =====================================================================
            🔷 الخصائص المميزة (Key Points)
            =====================================================================
            1️⃣ Sorted by Key:
                - يتم ترتيب العناصر حسب الـ Key تصاعديًا (Ascending Order) بشكل افتراضي.
                - يمكن تمرير كائن Comparer مخصص لتحديد الترتيب الذي تريده.

            2️⃣ Efficient Operations:
                - الإضافة (Add)
                - الحذف (Remove)
                - البحث (ContainsKey / ContainsValue)
                - كلها تتم في وقت (O(log n)) بفضل استخدام الـ Red-Black Tree.

            3️⃣ No Duplicates:
                - لا يمكن تكرار نفس الـ Key.
                - لكن يمكن أن تتكرر الـ Values.

            4️⃣ Access Order:
                - ترتيب الوصول للعناصر هو نفس ترتيب المفاتيح (Sorted by Key).

            =====================================================================
            🔷 الفرق بين Dictionary و SortedDictionary
            =====================================================================
            | المقارنة                    | Dictionary<TKey, TValue>          | SortedDictionary<TKey, TValue>        |
            |------------------------------|----------------------------------|-------------------------------------- |
            | الترتيب                     | غير مرتب                         | مرتب حسب المفتاح                     |
            | الأداء                      | أسرع في البحث (O(1))             | أبطأ نسبيًا (O(log n))               |
            | البنية الداخلية             | Hash Table                        | Red-Black Tree                       |
            | استخدام مناسب عندما          | لا يهم ترتيب العناصر             | تحتاج ترتيب دائم للمفاتيح           |
            | خاصية المقارنات المخصصة     | لا                                | نعم (باستخدام Comparer)              |

            =====================================================================
            🔷 إنشاء واستخدام SortedDictionary
            =====================================================================
            */


            // ✅ إنشاء كائن من SortedDictionary
            //    SortedDictionary<int, string> students1 = new SortedDictionary<int, string>()
            //{
            //    { 3, "Omar" },
            //    { 1, "Ahmed" },
            //    { 2, "Sara" }
            //};

            //    // ✅ عرض العناصر - ستظهر مرتبة تلقائيًا حسب الـ Key
            //    Console.WriteLine("📘 قائمة الطلاب (مرتبة حسب الرقم):");
            //    foreach (KeyValuePair<int, string> kv in students1)
            //    {
            //        Console.WriteLine($"Key: {kv.Key}, Value: {kv.Value}");
            //    }

            //    // ✅ إضافة عنصر جديد
            //    students1.Add(4, "Nour");

            //    // ✅ تعديل قيمة موجودة
            //    students1[2] = "Salma";

            //    // ✅ حذف عنصر
            //    students1.Remove(3);

            //    // ✅ التحقق من وجود مفتاح
            //    if (students1.ContainsKey(1))
            //    {
            //        Console.WriteLine("\n✅ الطالب ذو المفتاح 1 موجود.");
            //    }

            //    // ✅ التحقق من وجود قيمة
            //    if (students1.ContainsValue("Nour"))
            //    {
            //        Console.WriteLine("✅ توجد طالبة اسمها Nour.");
            //    }

            //    // ✅ الوصول إلى عنصر معين
            //    Console.WriteLine($"\n📌 الطالب رقم 2 هو: {students1[2]}");

            //    // ✅ استخدام LINQ لعمل Range Query
            //    var range = students1.Where(kv => kv.Key >= 1 && kv.Key <= 3);
            //    Console.WriteLine("\n📗 الطلاب من 1 إلى 3:");
            //    foreach (var kv in range)
            //    {
            //        Console.WriteLine($"Key: {kv.Key}, Value: {kv.Value}");
            //    }

            //    // ✅ عرض عدد العناصر
            //    Console.WriteLine($"\n📊 إجمالي عدد الطلاب: {students1.Count}");

            //    // ✅ مسح جميع العناصر
            //    students.Clear();
            //    Console.WriteLine($"📉 بعد المسح، عدد العناصر: {students1.Count}");





            /*
            =====================================================================
            🔷 ملخص سريع:
            =====================================================================
            ✅ SortedDictionary<TKey, TValue>:
                - تخزن البيانات كمفاتيح وقيم.
                - ترتب المفاتيح تلقائيًا.
                - تستخدم Red-Black Tree.
                - زمن العمليات: O(log n).
                - مثالية لو عايز بياناتك دايمًا مرتبة حسب المفتاح.
            =====================================================================
            */

            #endregion

            #region Example 01
            //Console.WriteLine(new string('=', 50));
            //SortedDictionary<string, int> phon1 = new SortedDictionary<string, int>()
            //{
            //    ["Salma"] = 111,
            //    ["Rawan"] = 222,
            //    ["aya"] = 333,
            //    ["Youssef"] = 444
            //};
            ////بيرتب علي حسب ال كي 


            //foreach(KeyValuePair< string,int> kvp1 in phon1)
            //    Console.WriteLine(kvp1);

            ////مثلا عايز اعكس الترتيب 

            //Console.WriteLine(new string('=', 50));
            //SortedDictionary<string, int> phon2 = new SortedDictionary<string, int>(new StringDecComparer())
            //{
            //    ["Salma"] = 111,
            //    ["Rawan"] = 222,
            //    ["aya"] = 333,
            //    ["Youssef"] = 444
            //};
            ////بيرتب علي حسب ال كي 


            //foreach (KeyValuePair<string, int> kvp1 in phon2)
            //    Console.WriteLine(kvp1);



            #endregion

            #region Example 02

            //Console.WriteLine(new string('=', 50));
            //Employee employee1 = new Employee(10, "mariam", 5000);
            //Employee employee2 = new Employee(20, "omar", 7000);
            //Employee employee3 = new Employee(30, "aya", 9000);

            //SortedDictionary<Employee, string> SortedDictionary = new()
            //{
            //    [employee2] = "2nd",
            //    [employee1] = "1st",
            //    [employee3] = "3rd"
            //};


            //foreach(KeyValuePair<Employee,string> item in SortedDictionary)
            //    Console.WriteLine(item); //ايه الهطل ده 
            //                              // طب انت لمي يجي يرتي هيرتب علي حسب ايه 
            //  //بص كده هو هيرتب علي حسب الايضي 
            //Console.WriteLine(new string('=', 50));
            ////تعالي بقا نسرتب علي حسب الاسم من كبير لي الصغر

            //SortedDictionary<Employee, string> SortedDictionary1 = new(SortedDictionary, new EmployeeNameComparer());

            //foreach(KeyValuePair<Employee, string> item in SortedDictionary1)
            //    Console.WriteLine(item);



            #endregion


            #endregion


            #region SortedList<TKey, TValue> - Generic Collection
            /*
             🔹 التعريف:
                SortedList<TKey, TValue> هي Collection (مجموعة) بتخزن بيانات على شكل (Key - Value) 
                زي Dictionary، لكن بفرق إنها بترتب العناصر تلقائياً حسب الـ Key.

             🔹 الترتيب:
                - بيتم ترتيب العناصر بشكل تصاعدي بناءً على قيمة الـ Key.
                - تقدر تغيّر طريقة الترتيب عن طريق تمرير IComparer مخصص في الـ Constructor.

             🔹 المساحة والأداء:
                - SortedList بتستخدم Array داخلياً، وده بيخليها أسرع في البحث لكنها أبطأ في الإضافة أو الحذف.
                - مناسبة لما تكون البيانات صغيرة أو شبه ثابتة ومحتاجها مرتبة دايماً.

             🔹 Namespace:
                System.Collections.Generic

             🔹 Syntax:
                SortedList<TKey, TValue> listName = new SortedList<TKey, TValue>();

             🔹 مثال بسيط:
            */

            // إنشاء SortedList فيها مفاتيح من نوع int وقيم من نوع string
            //SortedList<int, string> students = new SortedList<int, string>();

            //// إضافة عناصر
            //students.Add(3, "Omar");
            //students.Add(1, "Ahmed");
            //students.Add(2, "Sara");

            //// ✅ العناصر بتتخزن مرتبة تلقائياً حسب الـ Key
            //Console.WriteLine("Students (Sorted by ID):");
            //foreach (KeyValuePair<int, string> student in students)
            //{
            //    Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
            //}

            ///*
            //   الناتج:
            //   ID: 1, Name: Ahmed
            //   ID: 2, Name: Sara
            //   ID: 3, Name: Omar
            //*/

            //// الوصول للعناصر
            //Console.WriteLine("\nName of ID 2: " + students[2]);

            //// تحديث قيمة مفتاح معين
            //students[3] = "Ali";

            //// حذف عنصر
            //students.Remove(1);

            //// التحقق من وجود مفتاح أو قيمة
            //Console.WriteLine("\nContains Key 2? " + students.ContainsKey(2));
            //Console.WriteLine("Contains Value 'Ali'? " + students.ContainsValue("Ali"));

            //// عرض عدد العناصر
            //Console.WriteLine("\nTotal Students: " + students.Count);



            /*
             🔹 أهم الخصائص (Properties):
                - Count: عدد العناصر.
                - Keys: ترجع جميع المفاتيح مرتبة.
                - Values: ترجع جميع القيم حسب ترتيب المفاتيح.

             🔹 أهم الدوال (Methods):
                - Add(key, value): لإضافة عنصر.
                - Remove(key): لحذف عنصر حسب المفتاح.
                - ContainsKey(key): يتحقق إذا كان المفتاح موجود.
                - ContainsValue(value): يتحقق إذا كانت القيمة موجودة.
                - Clear(): لمسح جميع العناصر.
                - IndexOfKey(key): ترجع فهرس المفتاح.
                - IndexOfValue(value): ترجع فهرس القيمة.

             🔹 ملاحظات:
                - لا يمكن تكرار نفس المفتاح، لكن القيم ممكن تتكرر.
                - لو أضفت مفتاح مكرر → هيرمي Exception.
                - الـ SortedList بترتب حسب المفتاح فقط، مش القيمة.

             🔹 الفرق بينها وبين الـ SortedDictionary:
                - SortedList: أسرع في البحث، أبطأ في الإضافة/الحذف (لأنها بتستخدم Array).
                - SortedDictionary: أبطأ في البحث، أسرع في الإضافة/الحذف (لأنها بتستخدم Tree).
            */

            Console.WriteLine(new string('=', 50));

            //SortedList<string, int> phonenote = new SortedList<string, int>()
            //{
            //    ["Salma"] = 11,
            //    ["Rawan"] = 222,
            //    ["Mariam"] = 333,
            //    ["Ahmed"] = 444
            //};

            //string valye = phonenote.Keys[2] ;
            //Console.WriteLine(valye);

            //string v1 = phonenote.GetKeyAtIndex(1);
            //Console.WriteLine(v1);



            //int v = phonenote.GetValueAtIndex(1);
            //Console.WriteLine(v);

            //foreach (KeyValuePair<string, int> item in phonenote)
            //    Console.WriteLine(item);


            //for (int i = 0; i < phonenote.Count; i++)
            //    Console.WriteLine(phonenote.Keys[i]);

            //for (int i = 0; i < phonenote.Count; i++)
            //    Console.WriteLine(phonenote.Values[i]);









            #endregion


            #region HashSet

            #region HashSet<T> - Generic Collection
            /*
             🔹 التعريف:
                HashSet<T> هي مجموعة (Collection) بتخزن عناصر من نفس النوع T 
                بدون تكرار (Unique Elements Only).

             🔹 المبدأ:
                - تعتمد على مفهوم الـ Hash Table في التخزين.
                - لا تسمح بإضافة عنصر مكرر (لو حاولت تضيف عنصر موجود، مش هيحصل Error لكن مش هيتضاف).


             🔹 الترتيب:
                - HashSet لا تحفظ ترتيب الإدخال.
                - ترتيب العناصر غير محدد لأن البيانات بتتخزن حسب قيمة الـ Hash لكل عنصر.

             🔹 Namespace:
                System.Collections.Generic

             🔹 Syntax:
                HashSet<T> setName = new HashSet<T>();
            */

            // إنشاء HashSet من نوع string
           // HashSet<string> fruits = new HashSet<string>();

           // // إضافة عناصر
           // fruits.Add("Apple");
           // fruits.Add("Banana");
           // fruits.Add("Orange");
           //// fruits.Add("Apple");  // ❌ مكررة، مش هتضاف

           // Console.WriteLine("Fruits in HashSet:");
           // foreach (string fruit in fruits)
           // {
           //     Console.WriteLine(fruit);
           // }

           // /*
           //  🔸 الناتج (الترتيب غير مضمون):
           //      Apple
           //      Banana
           //      Orange
           // */

           // // التحقق من وجود عنصر
           // Console.WriteLine("\nContains Banana? " + fruits.Contains("Banana"));

           // // حذف عنصر
           // fruits.Remove("Orange");

           // // عدد العناصر
           // Console.WriteLine("\nCount: " + fruits.Count);

           // // دمج مجموعتين باستخدام UnionWith()
           // HashSet<string> tropicalFruits = new HashSet<string>() { "Mango", "Banana", "Pineapple" };
           // fruits.UnionWith(tropicalFruits);   // يضيف العناصر الغير موجودة فقط

           // Console.WriteLine("\nAfter UnionWith:");
           // foreach (string fruit in fruits)
           // {
           //     Console.WriteLine(fruit);
           // }

           // // تقاطع بين مجموعتين
           // HashSet<string> set1 = new HashSet<string>() { "A", "B", "C" };
           // HashSet<string> set2 = new HashSet<string>() { "B", "C", "D" };
           // set1.IntersectWith(set2);

           // Console.WriteLine("\nIntersection Result:");
           // foreach (string s in set1)
           // {
           //     Console.WriteLine(s);
           // }

           // // الفرق بين مجموعتين
               // HashSet<int> numbers1 = new HashSet<int>() { 1, 2, 3, 4 };
               // HashSet<int> numbers2 = new HashSet<int>() { 3, 4, 5, 6 };
           // numbers1.ExceptWith(numbers2);

           // Console.WriteLine("\nExceptWith Result:");
           // foreach (int num in numbers1)
           // {
           //     Console.WriteLine(num);
           // }



            /*
             🔹 أهم الخصائص (Properties):
                - Count: عدد العناصر.
                - Comparer: الـ EqualityComparer المستخدم لتحديد تساوي العناصر.

             🔹 أهم الدوال (Methods):
                - Add(item): لإضافة عنصر جديد.
                - Remove(item): لحذف عنصر.
                - Contains(item): يتحقق من وجود عنصر.
                - Clear(): لحذف كل العناصر.
                - UnionWith(other): دمج مع مجموعة أخرى بدون تكرار.
                - IntersectWith(other): يحتفظ فقط بالعناصر المشتركة.
                - ExceptWith(other): يحذف العناصر الموجودة في المجموعة الأخرى.
                - SymmetricExceptWith(other): يحتفظ بالعناصر الغير المشتركة بين المجموعتين.
                - IsSubsetOf(other): يتحقق إذا كانت المجموعة الحالية جزء من مجموعة أخرى.
                - IsSupersetOf(other): يتحقق إذا كانت تحتوي على كل عناصر مجموعة أخرى.

             🔹 ملاحظات:
                - HashSet لا تسمح بالقيم المكررة.
                - لا يمكن الوصول للعناصر عن طريق Index.
                - لا تحفظ ترتيب الإدخال.
                - الأداء ممتاز في البحث (O(1)) بسبب استخدام Hash Table.
            */
            #endregion

            Console.WriteLine(new string('=', 50));


            #region Example 01
            //HashSet<string> Names= new HashSet<string>();
            //Names.Add("Ahmed");
            //Names.Add("Omar");
            //Names.Add("aya");
            //Names.Add("Mohamed");
            //Names.Add("Mona");

            //foreach( string item in Names)
            //	Console.WriteLine(item);


            #endregion

            #region Example 02
            //HashSet<Employee> employees = new HashSet<Employee>()
            //{
            //    new Employee (10,"omar",6000),
            //    new Employee (20,"aya",5000),
            //    new Employee (30,"mariam",3000),
            //    new Employee (40,"ahmed",7000),
            //    new Employee (50,"mona",10000),

            //};

            //foreach (Employee emp in employees)
            //    Console.WriteLine(emp);
            /*
             * بص ركز هنا هو عمل ترتيب علشان انا عملنا 
             * IComparable انبلمنتشين لي الانترفيس اللي اسمه
             * id هنا هو بيرتب علي حسب ال 
             */


            #endregion




            #region Example 03

            //HashSet<Car> cars = new HashSet<Car>()
            //{
            //    new Car(10,"Bmw",291)
            //};

            //cars.Add(new Car(10, "BMW", 290));
            //cars.Add(new Car(20, "BYD", 280));
            //cars.Add(new Car(30, "TYOTA", 270));
            //cars.Add(new Car(10, "BMW", 290));
            //cars.Add(new Car(10, "BMW", 190));
            //Console.WriteLine(new string('=', 50));

            //foreach (Car car in cars)
            //    Console.WriteLine(car);


            //Car[] Arrayofcar =
            //{
            //    new Car(10, "BMW", 290),
            //    new Car(20, "BYD", 280),
            //    new Car(30, "TYOTA", 270),
            //    new Car(10, "BMW", 290),
            //    new Car(10, "BMW", 190),

            //};

            //HashSet<Car> arrayofcar1 = new(Arrayofcar);
            //Console.WriteLine(new string('=', 50));

            //foreach (Car car in arrayofcar1)
            //    Console.WriteLine(car);




            #endregion

            #region Example 04
            //HashSet<int> Numbers01 = [1, 2, 3, 4, 5];
            //HashSet<int> Numbers02 = [1, 2, 3, 4, 5];
            //Numbers01.SymmetricExceptWith(Numbers02);
            //bool result;
            //result= Numbers01.SetEquals(Numbers02);
            //Console.WriteLine(result);

            //foreach (int i in Numbers01)
            //	Console.WriteLine(i);

            //Unionwith ==> union without dublication
            //symetric exept with==>exist in number01 not in nuber02 or oppsite
            //Subset==> all elemnt in number01 esist number02 or equals
            //propersubsetof==>all elemnt in number01 esist number02 or not equals
            //overlaps==> any elemnt common

            //setequlas==> all elemnt equals 




            #endregion


            #endregion


            #region SortedSet<T> - Generic Collection
            /*
             🔹 التعريف:
                SortedSet<T> هي Collection (مجموعة) بتخزن عناصر من نفس النوع T
                بدون تكرار (Unique Elements Only) ومترتبة تصاعديًا بشكل تلقائي.

             🔹 المبدأ:
                - تشبه HashSet<T> في إنها لا تسمح بتكرار العناصر.
                - لكنها تختلف عنها إنها **تحافظ على ترتيب العناصر** (Ascending order).
                - داخليًا بتستخدم Binary Search Tree (Red-Black Tree).

             🔹 Namespace:
                System.Collections.Generic

             🔹 Syntax:
                SortedSet<T> setName = new SortedSet<T>();
            */
           // إنشاء SortedSet من نوع int
                SortedSet<int> numbers = new SortedSet<int>();

                // إضافة عناصر
                numbers.Add(5);
                numbers.Add(1);
                numbers.Add(3);
                numbers.Add(2);
               // numbers.Add(5); // ❌ مكرر، مش هيتضاف

                Console.WriteLine("Numbers in SortedSet:");
                foreach (int num in numbers)
                {
                    Console.WriteLine(num);
                }

                /*
                 🔸 الناتج:
                    1
                    2
                    3
                    5
                 ✅ العناصر مرتبة تلقائياً تصاعدياً
                */

                // التحقق من وجود عنصر
                Console.WriteLine("\nContains 3? " + numbers.Contains(3));

                // حذف عنصر
                numbers.Remove(2);

                Console.WriteLine("\nAfter Remove(2):");
                foreach (int num in numbers)
                {
                    Console.WriteLine(num);
                }

                // عدد العناصر
                Console.WriteLine("\nCount: " + numbers.Count);

                // إنشاء مجموعة أخرى
                SortedSet<int> evenNumbers = new SortedSet<int>() { 2, 4, 6, 8 };

                // عمليات المجموعات (Set Operations)
                SortedSet<int> unionSet = new SortedSet<int>(numbers);
                unionSet.UnionWith(evenNumbers);
                Console.WriteLine("\nUnionWith (دمج المجموعتين):");
                foreach (int n in unionSet)
                {
                    Console.WriteLine(n);
                }

                SortedSet<int> intersectSet = new SortedSet<int>(numbers);
                intersectSet.IntersectWith(evenNumbers);
                Console.WriteLine("\nIntersectWith (العناصر المشتركة):");
                foreach (int n in intersectSet)
                {
                    Console.WriteLine(n);
                }

                SortedSet<int> exceptSet = new SortedSet<int>(numbers);
                exceptSet.ExceptWith(evenNumbers);
                Console.WriteLine("\nExceptWith (العناصر غير الموجودة في المجموعة الثانية):");
                foreach (int n in exceptSet)
                {
                    Console.WriteLine(n);
                }



            /*
             🔹 أهم الخصائص (Properties):
                - Count: عدد العناصر.
                - Min: أقل عنصر في المجموعة.
                - Max: أكبر عنصر في المجموعة.
                - Comparer: الكائن المستخدم لتحديد الترتيب.

             🔹 أهم الدوال (Methods):
                - Add(item): لإضافة عنصر (يتجاهل العناصر المكررة).
                - Remove(item): لحذف عنصر.
                - Contains(item): يتحقق من وجود عنصر.
                - Clear(): لمسح كل العناصر.
                - UnionWith(other): دمج مع مجموعة أخرى.
                - IntersectWith(other): يحتفظ بالعناصر المشتركة فقط.
                - ExceptWith(other): يحذف العناصر المشتركة.
                - SymmetricExceptWith(other): يحتفظ بالعناصر الغير المشتركة فقط.
                - IsSubsetOf(other): هل المجموعة الحالية جزء من مجموعة أخرى.
                - IsSupersetOf(other): هل تحتوي على كل عناصر مجموعة أخرى.

             🔹 ملاحظات:
                - لا تسمح بتكرار العناصر.
                - ترتيب العناصر تصاعدي دائمًا حسب النوع أو الـ Comparer اللي بتحدده.
                - الأداء في البحث والإضافة جيد جدًا (O(log n)).
                - مناسبة لما تحتاج مجموعة فريدة *ومرتبة* في نفس الوقت.
            */



            #region Example 01

                Console.WriteLine(new string('=',50));
              SortedSet<int> Numbers = new() { 4, 6, 8, 9, 3, 2, 1, 7, 5 };

            foreach (int n in Numbers)
               Console.WriteLine(n);

            //عايز ارتب العكس 
            Console.WriteLine(new string('=', 50));
            SortedSet<int> Numbers1 = new( new IntDescComparer()) { 4, 6, 8, 9, 3, 2, 1, 7, 5 };

            foreach (int n in Numbers1)
                Console.WriteLine(n);



            #endregion

            #region Example 02
            Console.WriteLine(new string('=', 50));

            SortedSet<Car> cars = new SortedSet<Car>();
            cars.Add(new Car(10, "BMW", 290));
            cars.Add(new Car(20, "BYD", 280));
            cars.Add(new Car(30, "TYOTA", 270));

            foreach (Car car in cars)
                Console.WriteLine(car);


            #endregion


            #endregion





        }
    }
}