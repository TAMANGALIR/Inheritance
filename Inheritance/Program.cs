Car car = new Car() { Brand = "Lamborghini", Speed = 120, Seats = 4 };
Motorcycle moto = new Motorcycle() { Brand = "Porche", Speed = 90, HasCarrier = true };

car.Start();
car.DisplayInfo();
car.Stop();

moto.Start();
moto.DisplayInfo();
moto.Stop();
