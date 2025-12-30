using dronerace.classes;

class Program
{
    static async Task Main(string[] args)
    {
        AsyncRace.TwoDroneDeliveryJoined();
        AsyncRace.TwoDroneDeliveryNoJoin();

        AsyncRace.DroneDeliveryTwoTasks().Wait();
        await AsyncRace.RaceWithAsyncAwait();


    }
}