public static class ThreadStartDemo
{
  //Call Run in Main method
  public static void Run()
  {
    Thread main = Thread.CurrentThread;
    main.Name = "mainThread";
    Console.WriteLine($"Main thread started, Name = {main.Name}, ID = {Environment.CurrentManagedThreadId}");

    Work();
    Thread t = new Thread(Work);
    t.Name = "workerThread-1";
    t.Start();
    
    for(int i=0;i<100000;i++){}

    Console.WriteLine("main done");
  }

  private static void Work()
  {
    Thread t = Thread.CurrentThread;
    Console.WriteLine($"thread name = {t.Name}, ID = {Environment.CurrentManagedThreadId}");
  }
  
  
  /*
  -------------------------observation-------------------------
  main thread starts executing --> prints name and id
  same main thread calls the method: work
  new frame in same main thread's stack will appear
  main thread starts executing the work now
  gets current thread i.e. main and print name and id
  t.start() create new thread with name worker thread, and new id and new name
  now we have two threads 1-main thread 2-wroker thread 
  */

  /*
  -------------------------what happend-------------------------------
  1st run: 
  Main thread started, Name = mainThread, ID = 2
  thread name = mainThread, ID = 2
  thread name = workerThread-1, ID = 4
  main done
  
  2nd run:
  Main thread started, Name = mainThread, ID = 2
  thread name = mainThread, ID = 2
  main done
  thread name = workerThread-1, ID = 4
*/
/*
-------------------------why happned-------------------------------
Main thread creates worker thread, now we have two threads executing,
these threads are executed independantly, so we can't predict order
it depends upon which thread gets the core --> which is manged by OS
*/
  
}