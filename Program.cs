using LAB09;

Store warehouse = new Store();

Wooden wood = new Wooden(101, "Доски сосновые", DateTime.Now, 30, "Сосна", true);
Metal iron = new Metal(102, "Труба стальная", DateTime.Now, 365, "Сталь", 500.5);
Plastic plastic = new Plastic(103, "Пластиковые бутылки", DateTime.Now, 100, "ПЭТ", 1.4);
Chemical acid = new Chemical(104, "Серная кислота", DateTime.Now, 60, "Кислота", "1-й класс");
Metal expiredIron = new Metal(105, "Болт", DateTime.Now.AddDays(-10), 5, "Железо", 0.1);

warehouse.AddToStore(wood);
warehouse.AddToStore(iron);
warehouse.AddToStore(plastic);
warehouse.AddToStore(acid);
warehouse.AddToStore(expiredIron);

Console.WriteLine(warehouse.ToString());

warehouse.RemoveFromStore(iron);
warehouse.RemoveFromStore(expiredIron);
warehouse.RemoveFromStore(plastic);

Console.WriteLine(warehouse.ToString());