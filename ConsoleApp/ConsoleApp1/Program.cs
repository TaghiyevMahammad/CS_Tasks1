
//1)İki ədəd daxil edin. Onların cəmini hesablayıb ekranda göstərin.
#region

//Console.Write("Birinci ededi daxil edin: ");
//double a = double.Parse(Console.ReadLine());
//Console.Write("İkinci ededi daxil edin: ");
//double b = double.Parse(Console.ReadLine());
//double sum = a + b;
//Console.WriteLine($"Ededlerin cemi:{sum}");

#endregion

//2)Düzbucaqlının uzunluğunu və enini daxil edin. Sahəsini və perimetrini hesablayıb ekranda göstərin.
#region 

//Console.Write("Duzbucaqlinin uzunlugunu daxil edin: ");
//double a = double.Parse(Console.ReadLine());
//Console.Write("Duzbucaqlinin enini daxil edin: ");
//double b = double.Parse(Console.ReadLine());
//if (a <= 0 || b <= 0)
//{
//    Console.WriteLine("Duzbucaqlinin terefleri musbet olmalidir");
//    return;
//}
//else
//{
//    double sahe = a * b;
//    double perimetr = 2 * (a + b);
//    Console.WriteLine($"Duzbucaqlinin sahesi: {sahe}");
//    Console.WriteLine($"Duzbucaqlinin perimetri: {perimetr}");
//}

#endregion

//3)Müsbət üçrəqəmli ədəd daxil edin. Tam bölmə və qalıqdan istifadə edərək rəqəmlərinin cəmini hesablayıb ekranda göstərin. Nümunə: 345 → 3 + 4 + 5 = 12.
#region

//Console.Write("Musbet ucreqemli ededi daxil edin: ");
//int a = int.Parse(Console.ReadLine());
//int sum = 0;

//while (a > 0)
//{
//    sum += a % 10;
//    a = a /10;
//};

//Console.WriteLine($"Reqemlerin cemi: {sum}");

#endregion

//4)Verilmiş n tam ədədinin həm 3-ə, həm də 7-yə qalıqsız bölünüb - bölünmədiyini müəyyən edib nəticəni ekranda göstərin.
#region
//Console.Write("tam eded daxil edin: ");
//int n = int.Parse(Console.ReadLine());
//if (n % 21 == 0)
//{
//    Console.WriteLine("Eded  hem 3-e , hem 7-e qaliqsiz bolunur");
//}
//else
//{
//    Console.WriteLine("Eded  hem 3-e , hem 7-e qaliqsiz bolunMUR");
//}
#endregion

//5) n və m tam ədədləri verilir. Hər iki ədəd cütdürsə, onların cəmini hesablayıb ekranda göstərin.Əks halda, “Hər iki ədəd cüt deyil” yazısını göstərin
#region

//Console.Write("1ci ededi daxil edin : ");
//int n = int.Parse(Console.ReadLine());
//Console.Write("2ci ededi daxil edin : ");
//int m = int.Parse(Console.ReadLine());
//int sum = 0;

//if (n % 2 == 0 &&  m % 2 == 0)
//{
//    sum = n + m;
//    Console.WriteLine($"Ededlerin cemi : {sum}");
//}
//else
//{
//    Console.WriteLine("Her iki eded cut deyil");
//}

#endregion

//6) Verilmiş n və m tam ədədləri (n < m) arasındakı tək ədədlərin sayını tapıb ekranda göstərin. n və m sərhədlərini hesaba daxil etməyin
#region

//Console.Write("n ededini daxil edin : ");
//int n = int.Parse(Console.ReadLine());
//Console.Write("m ededini daxil edin : ");
//int m = int.Parse(Console.ReadLine());
//int say = 0;

//if (n%2 ==0)
//{
//    n = n + 1;
//}
//else
//{
//    n = n + 2;
//}

//while (n < m) 
//{
//    say = say + 1;
//    n = n + 2;
//}

//Console.WriteLine($"Araligdaki tek ededlerin sayi : {say}");

#endregion

//7)Verilmiş n tam ədədinin həm 2-yə, həm də 5-ə qalıqsız bölünüb - bölünmədiyini müəyyən edib nəticəni ekranda göstərin.
#region

//Console.Write("tam eded daxil edin: ");
//int n = int.Parse(Console.ReadLine());
//if (n % 2 == 0 && n % 5 ==0)
//{
//    Console.WriteLine("Eded  hem 2-e , hem 5-e qaliqsiz bolunur");
//}
//else
//{
//    Console.WriteLine("Eded  hem 2-e , hem 5-e qaliqsiz bolunMUR");
//}

#endregion

//8)n və m tam ədədləri verilir. Hər iki ədəd təkdirsə, onların hasilini hesablayıb ekranda göstərin.Əks halda, “Hər iki ədəd tək deyil” yazısını göstərin.
#region
//Console.Write("1ci ededi daxil edin : ");
//int n = int.Parse(Console.ReadLine());
//Console.Write("2ci ededi daxil edin : ");
//int m = int.Parse(Console.ReadLine());
//int mult = 1;

//if (n % 2 != 0 && m % 2 != 0)
//{
//    mult = n * m;
//    Console.WriteLine($"Ededlerin hasili : {mult}");
//}
//else
//{
//    Console.WriteLine("Her iki eded tek deyil");
//}

#endregion

//9)Verilmiş n və m tam ədədləri (n < m) arasındakı cüt ədədlərin cəmini hesablayıb ekranda göstərin.n və m sərhədlərini hesaba daxil etməyin.
#region

//Console.Write("n ededini daxil edin : ");
//int n = int.Parse(Console.ReadLine());
//Console.Write("m ededini daxil edin : ");
//int m = int.Parse(Console.ReadLine());
//int sum = 0;

//if (n % 2 == 0)
//{
//    n = n + 2;
//}
//else
//{
//    n = n + 1;
//}

//while (n<m)
//{
//    sum = sum + n;
//    n = n + 2;
//}

//Console.WriteLine($"Cut ededlerin cemi : {sum} ");

#endregion

//10)Məhsulun qiymətini və alıcının verdiyi pulu daxil edin. Pul kifayətdirsə, qaytarılacaq məbləği, əks halda çatışmayan məbləği ekranda göstərin.
#region

//Console.Write("Mehsulun qiymeti : ");
//decimal a = decimal.Parse(Console.ReadLine());
//Console.Write("Alicinin verdiyi pul : ");
//decimal b = decimal.Parse(Console.ReadLine());
//decimal diff = 0;

//if (b >= a)
//{
//    diff = b - a;
//    Console.WriteLine($"Qaytarilacag mebleg : {diff}");
//}
//else
//{
//    diff = a - b;
//    Console.WriteLine($"Catismayan mebleg : {diff} ");
//}

#endregion

//11)Yaşı daxil edin. Yaş 12-dən azdırsa, bilet 5 manat, əks halda 8 manatdır.Biletin qiymətini ekranda göstərin.
#region

//Console.Write("Yasi daxil edin : ");
//int age = int.Parse(Console.ReadLine());
//if (age < 12)
//{
//    Console.WriteLine("Bilet 5 manatdir");
//}
//else
//{
//    Console.WriteLine("Bilet 8 manatdir");
//}

#endregion

//12)0–100 aralığında bal daxil edin. Bal 51 və ya daha çoxdursa, “Keçdi”, əks halda “Kəsildi” yazısını göstərin.
#region 
//Console.Write("0-100 araliginda bal daxil edin : ");

//int score = int.Parse(Console.ReadLine());
//if (score >= 51)
//{
//    Console.WriteLine("Kecdi");
//}
//else
//{
//    Console.WriteLine("Kesildi");
//}

#endregion

//13)Sifarişin məbləğini daxil edin. Məbləğ 50 manat və ya daha çoxdursa, çatdırılma pulsuzdur. Əks halda 5 manat əlavə edin. Yekun məbləği göstərin.
#region

//Console.Write("Sifarişin meblegini daxil edin : ");
//decimal price = decimal.Parse(Console.ReadLine());
//if (price >= 50)
//{
//    Console.WriteLine($"Yekun mebleg : {price}");
//}
//else
//{
//    price += 5;
//    Console.WriteLine($"Yekun mebleg : {price}");
//}


#endregion

//14)Tam ədəd daxil edin. Ədədin müsbət, mənfi və ya sıfır olduğunu müəyyən edib ekranda göstərin.
#region

//Console.Write("Tam eded daxil edin : ");
//int num = int.Parse(Console.ReadLine());
//if (num > 0)
//{
//    Console.WriteLine("Musbetdir");
//}

//else if  (num < 0)
//{
//    Console.WriteLine("Menfidir");
//}
//else
//{
//    Console.WriteLine("0 dir");
//}

#endregion

//15)Müsbət n tam ədədini daxil edin. Dövrdən istifadə edərək 1-dən n-ə qədər bütün tam ədədləri ekranda göstərin. Hər iki sərhəd daxildir.
#region

//Console.Write("Musbet tam eded daxil edin : ");
//int n = int.Parse(Console.ReadLine());
//for (int i = 1; i <= n; i++)
//{
//    Console.WriteLine(i);
//}

#endregion

//16)Müsbət n tam ədədini daxil edin. Dövrdən istifadə edərək 1-dən n-ə qədər bütün tam ədədlərin cəmini hesablayıb göstərin. Hər iki sərhəd daxildir.
#region

//Console.Write("Musbet tam eded daxil edin : ");
//int n = int.Parse(Console.ReadLine());
//int sum = 0;
//for (int i = 1; i <= n; i++)
//{
//    sum = sum + i;
//}

//Console.WriteLine($"Ededlerin cemi: {sum}");

#endregion

//17)Bir tam ədəd daxil edin. Onun 1-dən 10-a qədər ədədlərə vurulmasının nəticələrini ekranda göstərin.
#region

//Console.Write("Tam eded daxil edin : ");
//int num = int.Parse(Console.ReadLine());
//int mult = 1;
//for (int i = 1; i <= 10; i++)
//{
//    mult = num * i;
//    Console.WriteLine(mult);
//}

#endregion

//18)7 günün hər biri üçün oxunan səhifə sayını növbə ilə daxil edin. Həftə ərzində oxunan səhifələrin ümumi sayını hesablayıb göstərin.
#region

//int sum = 0;
//for (int i = 1;i <= 7;i++)
//{
//    Console.Write($"Sehife sayi Gun {i} : ");
//    int n = int.Parse(Console.ReadLine());
//    sum = sum + n;
//}
//Console.WriteLine($"Cemi sehife sayi : {sum}");

#endregion

//19)Müsbət n tam ədədini daxil edin. n-dən başlayaraq 1-ə qədər ədədləri azalan sıra ilə ekranda göstərin.
#region

//Console.Write("Musbet tam eded daxil edin : ");
//int n = int.Parse(Console.ReadLine());
//for (int i = n; i >= 1; i--)
//{
//    Console.WriteLine(i);
//}

#endregion

//20)Tələbə sayını, sonra hər tələbənin 0–100 aralığında balını daxil edin. 51 və daha çox bal alanlar imtahandan keçir. Keçən və kəsilən tələbələrin sayını göstərin.
#region

//Console.Write("Telebe sayini daxil edin :");
//int n = int.Parse(Console.ReadLine());
//int kecen = 0;
//int kesilen = 0;

//for (int i = 0; i < n; i++)
//{
//    Console.Write("Bali daxil edin : ");
//    int score = int.Parse(Console.ReadLine());
//    if (score >=51)
//    {
//        kecen++;
//    }
//    else
//    {
//        kesilen++;
//    }
//}

//Console.WriteLine($"Kecen telebelerin sayi : {kecen}");
//Console.WriteLine($"Kesilen telebelerin sayi : {kesilen}");

#endregion

//21)Neçə ədəd daxil ediləcəyini bildirmək üçün müsbət n tam ədədini daxil edin.Sonra n tam ədədi növbə ilə daxil edin. Yalnız müsbət ədədlərin cəmini hesablayıb göstərin.
#region

//Console.Write("Daxil edilecek eded sayi : ");
//int n = int.Parse(Console.ReadLine());
//int sum = 0;
//for (int i = 0;i<n;i++)
//{
//    Console.Write("Ededi daxil edin : ");
//    int num = int.Parse(Console.ReadLine());
//    if (num > 0)
//    {
//        sum = sum + num;
//    }
//}
//Console.WriteLine($"Musbet ededlerin cemi : {sum} ");

#endregion

//22)Müsbət tam ədəd daxil edin. Tam bölmə və qalıqdan istifadə edərək rəqəmlərini tərsinə düzün və nəticəni göstərin. Nümunə: 472 → 274; 1200 → 21.
#region

//Console.Write("Musbet tam eded daxil edin : ");
//int num = int.Parse(Console.ReadLine());
//Queue<int> queue = new Queue<int>();

//while (num > 0)
//{
//    queue.Enqueue(num % 10);
//    num = num / 10;
//}
//int ters = 0;
//while (queue.Count > 0)
//{
//    ters = ters * 10 + queue.Dequeue();

//}
//Console.WriteLine($"Ededin tersi : {ters}");


#endregion

//23)Müsbət n tam ədədini daxil edin. Fibonacci ardıcıllığının ilk n ədədini göstərin.Ardıcıllıq 0 və 1 ilə başlayır; hər sonrakı ədəd əvvəlki iki ədədin cəmidir.Nümunə: n = 7 → 0, 1, 1, 2, 3, 5, 8.
#region

//Console.Write("Musbet tam eded daxil edin : ");
//int num = int.Parse(Console.ReadLine());
//int a = 0;
//int b = 1;
//int temp = 0;
//for (int i = 1; i <= num; i++)
//{
//    Console.Write(a + " ");
//    temp = a + b;
//    a = b;
//    b = temp;

//}



#endregion

//24)Əvvəlcə neçə ədəd daxil ediləcəyini bildirən müsbət n tam ədədini, sonra həmin n tam ədədi daxil edin. Ən böyük qiyməti tapın. Alqoritm bütün ədədlər mənfi olduqda da düzgün işləməlidir.
#region

//Console.Write("Ededlerin sayini daxil edin : ");
//int n = int.Parse(Console.ReadLine());
//int[] arr = new int[n];
//for (int i = 0; i < n; i++)
//{
//    Console.Write("Ededi daxil edin : ");
//    arr[i] = int.Parse(Console.ReadLine());

//}
//int temp = arr[0];
//for (int j=0; j < n; j++)
//{
//    if (arr[j] > temp)
//    {
//        temp = arr[j];
//    }
//}

//Console.WriteLine($"En boyuk eded : {temp}");
#endregion

//25)Müsbət tam ədədləri bir-bir daxil edin. Cəm 100-ə çatdıqda və ya 100-ü keçdikdə girişi dayandırın.Yekun cəmi və qəbul edilən ədədlərin sayını göstərin. Sıfır və mənfi ədədləri qəbul etməyin.
#region

//int sum = 0;
//int say = 0;
//while (sum < 100)
//{
//    Console.Write("Ededi daxil edin : ");
//    int num = int.Parse(Console.ReadLine());
//    if (num > 0)
//    {
//        sum = sum + num;
//        say++;
//    }
//    else
//    {
//        Console.WriteLine("Duzgun eded daxil edin");
//    }
//}

//Console.WriteLine($"Yekun cem : {sum}");
//Console.WriteLine($"Ededlerin sayi : {say}");



#endregion

//26)Düzgün şifrəni Code123 qəbul edin. İstifadəçiyə ən çox 3 cəhd verin. Şifrə düzgün daxil edilərsə, “Giriş uğurludur” göstərib alqoritmi dayandırın. Üç uğursuz cəhddən sonra “Giriş bloklandı” göstərin.
#region

//string code = "Code123";
//int num = 0;
//for (int i = 0; i <3;i++)
//{
//    Console.Write("Sifreni daxil edin:");
//    string check = Console.ReadLine();
//    if (check == code)
//    {
//        Console.WriteLine("Giris ugurludur");
//        num = 1;
//        break;
//    }
//}

//if (num !=1)
//{
//    Console.WriteLine("Giris Bloklandi");
//}

#endregion