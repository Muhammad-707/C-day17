

string name = Console.ReadLine();

Dog dog = new Dog();
dog.SetName(name);

Console.WriteLine(dog.GetName());
dog.Eat();