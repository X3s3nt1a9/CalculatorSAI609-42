using CalculatorCore;

namespace CalculatorTests;

[TestClass]
public sealed class CalculatorViewModelTests
{
    private static CalculatorViewModel Press(string keys)
    {
        var vm = new CalculatorViewModel();
        foreach (var key in keys.Split(' '))
            vm.InputCommand.Execute(key);
        return vm;
    }

    private static CalculatorViewModel TypeText(string text)
    {
        var vm = new CalculatorViewModel();
        foreach (var ch in text)
        {
            var key = ch switch
            {
                '-' => "−",
                '/' => "÷",
                '*' => "×",
                _ => ch.ToString()
            };
            vm.InputCommand.Execute(key);
        }
        return vm;
    }

    [TestMethod]
    public void Дисплей_ПослеСоздания_ПоказываетНоль()
    {
        var vm = new CalculatorViewModel();

        Assert.AreEqual("0", vm.DisplayText);
    }

    [TestMethod]
    public void Цифра_Пять_ОтображаетПять()
    {
        var vm = new CalculatorViewModel();

        vm.InputCommand.Execute("5");

        Assert.AreEqual("5", vm.DisplayText);
    }

    [TestMethod]
    public void Цифры_ДвеЦифры_Дописываются()
    {
        var vm = Press("1 2");

        Assert.AreEqual("12", vm.DisplayText);
    }

    [TestMethod]
    public void Цифры_ВедущиеНули_Заменяются()
    {
        var vm = Press("0 0 7");

        Assert.AreEqual("7", vm.DisplayText);
    }

    [TestMethod]
    public void Точка_НажатаяДважды_ВтораяИгнорируется()
    {
        var vm = Press("1 . 5 . 2");

        Assert.AreEqual("1.52", vm.DisplayText);
    }

    [TestMethod]
    public void Удаление_УбираетПоследнююЦифру()
    {
        var vm = Press("1 2 3 ⌫");

        Assert.AreEqual("12", vm.DisplayText);
    }

    [TestMethod]
    public void Удаление_ПриОднойЦифре_ПоказываетНоль()
    {
        var vm = Press("5 ⌫");

        Assert.AreEqual("0", vm.DisplayText);
    }

    [TestMethod]
    public void БазовыеОперации_ПятьПлюсТри_РавноВосемь()
    {
        var vm = Press("5 + 3 =");

        Assert.AreEqual("8", vm.DisplayText);
    }

    [TestMethod]
    public void БазовыеОперации_ДвенадцатьПлюсТридцатьЧетыре_РавноСорокШесть()
    {
        var vm = Press("1 2 + 3 4 =");

        Assert.AreEqual("46", vm.DisplayText);
    }

    [TestMethod]
    public void БазовыеОперации_ДевятьМинусЧетыре_РавноПять()
    {
        var vm = Press("9 − 4 =");

        Assert.AreEqual("5", vm.DisplayText);
    }

    [TestMethod]
    public void БазовыеОперации_ШестьУмножитьНаСемь_РавноСорокДва()
    {
        var vm = Press("6 × 7 =");

        Assert.AreEqual("42", vm.DisplayText);
    }

    [TestMethod]
    public void БазовыеОперации_ВосемьРазделитьНаДва_РавноЧетыре()
    {
        var vm = Press("8 ÷ 2 =");

        Assert.AreEqual("4", vm.DisplayText);
    }

    [TestMethod]
    public void БазовыеОперации_ОдинРазделитьНаЧетыре_РавноНольТочкаДвадцатьПять()
    {
        var vm = Press("1 ÷ 4 =");

        Assert.AreEqual("0.25", vm.DisplayText);
    }

    [TestMethod]
    public void БазовыеОперации_НольТочкаОдинПлюсНольТочкаДва_РавноНольТочкаТри()
    {
        var vm = Press("0 . 1 + 0 . 2 =");

        Assert.AreEqual("0.3", vm.DisplayText);
    }

    [TestMethod]
    public void ЦепочкаОпераций_СчитаетсяПоследовательно()
    {
        var vm = Press("2 + 3 × 4 =");

        Assert.AreEqual("20", vm.DisplayText);
    }

    [TestMethod]
    public void Операция_НажатаяДважды_ЗаменяетПредыдущую()
    {
        var vm = Press("5 + × 3 =");

        Assert.AreEqual("15", vm.DisplayText);
    }

    [TestMethod]
    public void Равно_НажатоеДважды_ПовторяетПоследнююОперацию()
    {
        var vm = Press("1 2 + 3 4 = =");

        Assert.AreEqual("80", vm.DisplayText);
    }

    [TestMethod]
    public void Равно_БезВторогоЧисла_ИспользуетТекущееКакВторойОперанд()
    {
        var vm = Press("5 + =");

        Assert.AreEqual("10", vm.DisplayText);
    }

    [TestMethod]
    public void СменаЗнака_Пять_ПоказываетМинусПять()
    {
        var vm = Press("5 ±");

        Assert.AreEqual("-5", vm.DisplayText);
    }

    [TestMethod]
    public void СменаЗнака_Дважды_ВозвращаетИсходноеЧисло()
    {
        var vm = Press("5 ± ±");

        Assert.AreEqual("5", vm.DisplayText);
    }

    [TestMethod]
    public void СменаЗнака_Ноль_ОстаетсяНулем()
    {
        var vm = Press("0 ±");

        Assert.AreEqual("0", vm.DisplayText);
    }

    [TestMethod]
    public void Процент_ПослеОперации_БеретПроцентОтПервогоЧисла()
    {
        var vm = Press("2 0 0 + 1 0 % =");

        Assert.AreEqual("220", vm.DisplayText);
    }

    [TestMethod]
    public void Процент_БезОперации_ПоказываетНоль()
    {
        var vm = Press("5 %");

        Assert.AreEqual("0", vm.DisplayText);
    }

    [TestMethod]
    public void УнарнаяОперация_КореньИзДевяти_РавноТри()
    {
        var vm = Press("9 √");

        Assert.AreEqual("3", vm.DisplayText);
    }

    [TestMethod]
    public void УнарнаяОперация_КвадратЧетырех_РавноШестнадцать()
    {
        var vm = Press("4 x²");

        Assert.AreEqual("16", vm.DisplayText);
    }

    [TestMethod]
    public void УнарнаяОперация_ОбратноеКЧетырем_РавноНольТочкаДвадцатьПять()
    {
        var vm = Press("4 1/x");

        Assert.AreEqual("0.25", vm.DisplayText);
    }

    [TestMethod]
    public void ОчисткаВвода_УдаляетТолькоТекущееЧисло()
    {
        var vm = Press("5 + 3 CE 4 =");

        Assert.AreEqual("9", vm.DisplayText);
    }

    [TestMethod]
    public void ПолнаяОчистка_СбрасываетВсеВключаяПовторРавно()
    {
        var vm = Press("2 × 3 = C 5 =");

        Assert.AreEqual("5", vm.DisplayText);
    }

    [TestMethod]
    public void НекорректнаяОперация_ДелениеНаНоль_ПоказываетОшибку()
    {
        var vm = Press("5 ÷ 0 =");

        Assert.AreEqual("Error", vm.DisplayText);
    }

    [TestMethod]
    public void НекорректнаяОперация_КореньИзОтрицательного_ПоказываетОшибку()
    {
        var vm = Press("9 ± √");

        Assert.AreEqual("Error", vm.DisplayText);
    }

    [TestMethod]
    public void НекорректнаяОперация_ОбратноеКНулю_ПоказываетОшибку()
    {
        var vm = Press("0 1/x");

        Assert.AreEqual("Error", vm.DisplayText);
    }

    [TestMethod]
    public void СостояниеОшибки_ВводЦифрыИгнорируется()
    {
        var vm = Press("5 ÷ 0 = 7");

        Assert.AreEqual("Error", vm.DisplayText);
    }

    [TestMethod]
    public void ПолнаяОчистка_ПослеОшибки_ПозволяетСноваВводить()
    {
        var vm = Press("5 ÷ 0 = C 7");

        Assert.AreEqual("7", vm.DisplayText);
    }

    [TestMethod]
    public void ОчисткаВвода_ПослеОшибки_СбрасываетКалькулятор()
    {
        var vm = Press("5 ÷ 0 = CE");

        Assert.AreEqual("0", vm.DisplayText);
    }

    [TestMethod]
    public void Равно_ДобавляетЗаписьВИсторию()
    {
        var vm = Press("5 + 3 =");

        Assert.HasCount(1, vm.History);
        Assert.AreEqual("5 + 3 =", vm.History[0].Expression);
        Assert.AreEqual("8", vm.History[0].Result);
    }

    [TestMethod]
    public void ВызовИзИстории_ВыводитРезультатНаДисплей()
    {
        var vm = Press("1 + 1 =");
        var item = vm.History[0];
        vm.InputCommand.Execute("9");

        vm.RecallHistoryCommand.Execute(item);

        Assert.AreEqual("2", vm.DisplayText);
    }

    [TestMethod]
    public void СохранениеВПамять_СохраняетЗначениеСДисплея()
    {
        var vm = Press("5");

        vm.MemoryStoreCommand.Execute(null);

        Assert.HasCount(1, vm.Memory);
        Assert.AreEqual(5.0, vm.Memory[0].Value);
    }

    [TestMethod]
    public void ПрибавлениеКПамяти_СкладываетСВерхнимЭлементом()
    {
        var vm = Press("5");
        vm.MemoryStoreCommand.Execute(null);
        vm.InputCommand.Execute("3");

        vm.MemoryAddCommand.Execute(null);

        Assert.AreEqual(8.0, vm.Memory[0].Value);
    }

    [TestMethod]
    public void ВычитаниеИзПамяти_ВычитаетИзВерхнегоЭлемента()
    {
        var vm = Press("5");
        vm.MemoryStoreCommand.Execute(null);
        vm.InputCommand.Execute("2");

        vm.MemorySubtractCommand.Execute(null);

        Assert.AreEqual(3.0, vm.Memory[0].Value);
    }

    [TestMethod]
    public void ПрибавлениеКПамяти_КогдаПамятьПуста_СоздаетЭлемент()
    {
        var vm = Press("7");

        vm.MemoryAddCommand.Execute(null);

        Assert.AreEqual(7.0, vm.Memory[0].Value);
    }

    [TestMethod]
    public void ВызовИзПамяти_ВыводитВерхнийЭлементНаДисплей()
    {
        var vm = Press("5");
        vm.MemoryStoreCommand.Execute(null);
        vm.InputCommand.Execute("C");

        vm.RecallMemoryCommand.Execute(null);

        Assert.AreEqual("5", vm.DisplayText);
    }

    [TestMethod]
    public void ОчисткаПамяти_БезПараметра_ОчищаетВсюПамять()
    {
        var vm = Press("5");
        vm.MemoryStoreCommand.Execute(null);

        vm.MemoryClearCommand.Execute(null);

        Assert.HasCount(0, vm.Memory);
    }

    [TestMethod]
    public void ОчисткаПамяти_СЭлементом_УдаляетТолькоЭтотЭлемент()
    {
        var vm = Press("5");
        vm.MemoryStoreCommand.Execute(null);
        vm.InputCommand.Execute("7");
        vm.MemoryStoreCommand.Execute(null);
        var first = vm.Memory[1];

        vm.MemoryClearCommand.Execute(first);

        Assert.HasCount(1, vm.Memory);
        Assert.AreEqual(7.0, vm.Memory[0].Value);
    }


    [TestMethod]
    public void Сценарий_НичегоНеНажато_НаДисплееНоль()
    {
        var vm = TypeText("");

        Assert.AreEqual("0", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_Ввод3_НаДисплее3()
    {
        var vm = TypeText("3");

        Assert.AreEqual("3", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_Ввод32_НаДисплее32()
    {
        var vm = TypeText("32");

        Assert.AreEqual("32", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс_НаДисплее12НеНоль()
    {
        var vm = TypeText("12+");

        Assert.AreEqual("12", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34_НаДисплее34()
    {
        var vm = TypeText("12+34");

        Assert.AreEqual("34", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34Равно_НаДисплее46()
    {
        var vm = TypeText("12+34=");

        Assert.AreEqual("46", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34РавноРавно_НаДисплее80()
    {
        var vm = TypeText("12+34==");

        Assert.AreEqual("80", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34РавноРавноРавно_НаДисплее114()
    {
        var vm = TypeText("12+34===");

        Assert.AreEqual("114", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34Плюс_НаДисплее46()
    {
        var vm = TypeText("12+34+");

        Assert.AreEqual("46", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34Плюс56_НаДисплее56()
    {
        var vm = TypeText("12+34+56");

        Assert.AreEqual("56", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34Равно78_НаДисплее78()
    {
        var vm = TypeText("12+34=78");

        Assert.AreEqual("78", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34Равно78Минус_НаДисплее78()
    {
        var vm = TypeText("12+34=78-");

        Assert.AreEqual("78", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34Равно78Минус9_НаДисплее9()
    {
        var vm = TypeText("12+34=78-9");

        Assert.AreEqual("9", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_12Плюс34Равно78Минус9Равно_НаДисплее69()
    {
        var vm = TypeText("12+34=78-9=");

        Assert.AreEqual("69", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_2ПлюсРавно_НаДисплее4()
    {
        var vm = TypeText("2+=");

        Assert.AreEqual("4", vm.DisplayText);
    }

    [TestMethod]
    public void Сценарий_2РазделитьНа0Равно_ВыводитСообщениеОбОшибкеИНеПадает()
    {
        var vm = TypeText("2/0=");

        Assert.AreEqual(DisplayConstants.Error, vm.DisplayText);
    }
}
