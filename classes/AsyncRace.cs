
namespace dronerace.classes;

public static class AsyncRace
{
    public static void TwoDroneDeliveryJoined()
    {
        Console.WriteLine("Delivery initiated");
        var drone1 = new DroneModel("Dronus Marinius", 9, 100);
        var rute1 = new Thread(CheckpointCounter);
        rute1.Start(drone1);

        var drone2 = new DroneModel("Dronald Duck", 5, 350);
        var rute2 = new Thread(CheckpointCounter);
        rute2.Start(drone2);
        rute1.Join();
        rute2.Join();
        Console.WriteLine("Both deliveries finalized");
    }
    public static void TwoDroneDeliveryNoJoin()
    {
        Console.WriteLine("Delivery initiated");
        var drone1 = new DroneModel("NOJOIN Dronus Marinius", 4, 100);
        var rute1 = new Thread(CheckpointCounter);
        rute1.Start(drone1);

        var drone2 = new DroneModel("NOJOIN Dronald Duck", 7, 350);
        var rute2 = new Thread(CheckpointCounter);
        rute2.Start(drone2);

        Console.WriteLine("NOJOIN Both deliveries finalized");
    }
    public static void CheckpointCounter(object? state)
    {
        var counter = (DroneModel)state!;
        Console.WriteLine($"{counter.Name} has started its course...");
        for (var i = 0; i < counter.MaxCheckpoint + 1; i++)
        {
            Thread.Sleep(counter.DelayMs);
            Console.WriteLine($"{counter.Name} is at checkpoint {i} out of {counter.MaxCheckpoint}.");

        }
        Console.WriteLine("Finito.");
    }

    public static Task DroneDeliveryTwoTasks()
    {
        var masterTcs = new TaskCompletionSource();

        var drone1 = new DroneModel("Drobert", 6, 100);
        var drone2 = new DroneModel("Dromulus", 4, 350);

        var rute1 = DroneRaceWithTcs(drone1);
        var rute2 = DroneRaceWithTcs(drone2);

        Task.WhenAll(rute1, rute2).ContinueWith(allTasks =>
        {
            if (allTasks.IsFaulted)
            {
                masterTcs.SetException(allTasks.Exception);

            }
            else
            {
                Console.WriteLine("All deliveries completed");
                masterTcs.SetResult();
            }
        });
        return masterTcs.Task;

    }
    private static Task DroneRaceWithTcs(DroneModel model)
    {
        var tcs = new TaskCompletionSource();
        Task.Run(() =>
        {
            try
            {
                Console.WriteLine($"Task {model.Name} is starting its route...");
                RaceWithTaskGetAwaiter(model, tcs);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        });
        return tcs.Task;
    }
    private static void RaceWithTaskGetAwaiter(DroneModel model, TaskCompletionSource source)
    {
        var currentCheckpoint = 0;

        void RecursiveCheckpoint()
        {
            try
            {
                if (currentCheckpoint <= model.MaxCheckpoint)
                {
                    var delayTask = Task.Delay(model.DelayMs);
                    Console.WriteLine($"Task {model.Name} is at checkpoint {currentCheckpoint} out of {model.MaxCheckpoint}.");
                    var awaiter = delayTask.GetAwaiter();
                    awaiter.OnCompleted(() =>
                    {
                        currentCheckpoint++;
                        RecursiveCheckpoint();
                    });
                }
                else
                {
                    Console.WriteLine($"Task {model.Name} has completed its route.");
                    source.SetResult();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Task {model.Name} has encountered an exception.");
                source.SetException(ex);
            }
        }
        RecursiveCheckpoint();
    }
    public async static Task RaceWithAsyncAwait()
    {
        Console.WriteLine("start asyn race + await");
        var drone1 = new DroneModel("Asyncus Dronius", 3, 300);
        var drone2 = new DroneModel("Asyncronald Dronalino", 4, 250);

        var task1 = AsyncAwaitDrone(drone1);
        var task2 = AsyncAwaitDrone(drone2);
        await Task.WhenAll(task1, task2);
        Console.WriteLine("All drones finished racing");
    }
    private static async Task AsyncAwaitDrone(DroneModel model)
    {
        Console.WriteLine($"Async task {model.Name} starting");
        for (var i = 0; i <= model.MaxCheckpoint; i++)
        {
            await Task.Delay(model.DelayMs);
            Console.WriteLine($"Async task {model.Name} has finished {i}/{model.MaxCheckpoint}");
        }
        Console.WriteLine($"Async task {model.Name} is finished racing");
    }
}