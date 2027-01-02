public static class ThreadJoinDemo
{
  public static void Run()
  {
    Thread main = Thread.CurrentThread;
    main.Name = "mainThread";
    Console.WriteLine($"Main thread started, Name = {main.Name}, Id ={Environment.CurrentManagedThreadId}");
    
    //creating worker thread object
    Thread workerThread = new Thread(Work);
    workerThread.Name = "workerThread";
    workerThread.Start();

    //waiting for worker thread to finish 
    //it adds the currrent i.e. main thread in waitlist of workerThread
    //i.e. main thread's status becomes suspended until worker thread is finsihed.
    //OS moves main thread from ready list to wait list, 
    // so scheduler never allocates the core to the main thread
    workerThread.Join();

    Console.WriteLine("Main thread finished");

  }

  private static void Work()
  {
    Thread currentThread = Thread.CurrentThread;
    Console.WriteLine($"Worker thread started, Name = {currentThread.Name}");

    //wait for 3sec
    //OS will keep this thread blocked for 3sec, i.e. simulating some operation'
    //OS timer will move this thread from blocked state to ready state
    //after sleep time
    Thread.Sleep(3000);

    Console.WriteLine("Worker thread execution finished");

  }

  /*
  Observation:
  1)When Main method calls RUN,i.e main thread execution starts
  2)frame for RUN method is created at main thread stack
  3)prints main thread started
  4)worker thread object is created, and start method is called
  5)as start is called, frame for it is created and workerthread is now created
  6)we have two threads : main thread as well as workerthreads, both runs independantly
  7)main thread, executes the 19th line, so it creates new frame for join
  8)Join waits until the wroker thread is finished
  9)when we do join, it adds current thread to the workerThread waitlist and this
  main thread is blocked untill the worker thread is finished
  10)after worker thread is finished, os pusts the main thread back to ready list
  ,so scheduler can pickt hat main thread agaianf or core
  11)prints Main thread 
  
  what is guranteed???
  after worker thread is created,
  worker thread suppose haven't finished yet,and main thread starts executing next line
  it executes the join method, now main thread is blocked untill worker thread finished
  ===>workerThread alwawys finished before the main thread
  */

  /*
  output:
  Main thread started, Name = mainThread, Id =2
  Worker thread started, Name = workerThread
  Worker thread execution finished
  Main thread finished
  */

  /*
  Note: main thread waits until all foreground threads finish their execution
  */
}