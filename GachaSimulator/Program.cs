GachaManager manager1 = GachaManager.GetInstance();
GachaManager manager2 = GachaManager.GetInstance();

manager1.PerformPull();

Console.WriteLine("Total pulls from manager 1: " + manager1.TotalPulls);
Console.WriteLine("Total pulls from manager 2: " + manager2.TotalPulls);

Console.WriteLine("Are these the same manager? " + (manager1 == manager2));