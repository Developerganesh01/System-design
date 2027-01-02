public static class TwoWorkerThread
{
  public static void Run()
  {
    //Run is called from main thread
    //main thread creates and starts two threads
    Thread t1 = new Thread(Work);
    Thread t2 = new Thread(Work);
    t1.Name = "T1";
    t2.Name = "T2";

    //Two threads will be created and waits until setup code of threads are executed
    t1.Start();
    t2.Start();
  }

  private static void Work()
  {
    Thread currentThread =  Thread.CurrentThread;
    int count = 5;
    for(int i=1;i<=count;i++)
    {
      Console.WriteLine($"{currentThread.Name} : {i}");
      Thread.Sleep(500);
    }
  }

  /*
  Observation:
      main Thread starts two thread:
       each thread have its own stack, so each thread have it own vairbale count
       the two threds execute independantly
       so order in which they print is not fixed, 
       we can get some numbers printed by T1 and some by T2 omn console
       but both will print 1 to 5 (final result : T1: 1, T1:2, T1:3...., same for T2);
       the sequence withing htread is fixed..i.e. 1 to 5
       but sequence between threds is not fixed, we can get T2:1 before T1:1, or anything
  */

  /*
  output:
  
  Run1:
    T1 : 1
    T2 : 1
    T2 : 2
    T2 : 3
    T2 : 4
    T2 : 5
    T1 : 2
    T1 : 3
    T1 : 4
    T1 : 5

  Run2:
    T2 : 1
    T2 : 2
    T2 : 3
    T2 : 4
    T2 : 5
    T1 : 1
    T1 : 2
    T1 : 3
    T1 : 4
    T1 : 5
  */
  
}