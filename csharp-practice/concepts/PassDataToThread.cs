public static class PassDataToThread
{
  public static void Run()
  {
    Console.WriteLine($"main thread started, ID = {Environment.CurrentManagedThreadId}");
    for(int i = 1; i <= 5; i++)
    {
      //temp
      //5 clsoure object is crated, in each closre temp is created
      //int temp =i;
      //Thread t = new Thread(()=> {Console.WriteLine(temp);});
      //t.Start();
      //bug
      //one closure object, with i feild, loop changes it , thred prints what they read
     Thread t = new Thread(()=> {Console.WriteLine(i);});
     t.Start();
    }   
  }
  //forEach every time it creates new variable, for loop creates i only one time for entire loop
  //so in forEach we already get new temp i.e. new closure eeven if we directly used it
  
  /*
  Observation:
  main thread started, in loop 1 to 5, for evry loop we create a thread
  while creating thread we have passed lambda function, and it doesn't have any parameter
  so i from main thread, is created at heap and shared to the threads
  ===>how it shared???
  ==>compiler creates a closure object on heap and keeps i field in it
  ==> as loop continues i value changes and thus closure value also changes
  ==>when thread starts executing it reads from closure, as we dont have fixed order of threads,
  ==>we start 1st thread, it doesn't guarentees that first thread immeditely executes
  => then we start 2nd thread and here value is also updated
  ==> so whenever thread gets executed it prints curent value of i
  ==> so we are not sure what would be value of i ,when thread starts execution it can be between [1 to 6];
  so whatever value thread reads, it gets printed.
  ==>note we don't get 1 2 3 4 5 always, it can be 2 2 3 4 5 may be 3 3 3 4 5 
  we won't get 1 1 2 3 4 as 2nd loop updates value to 2, and till then only one thread is created so 
  i=1 will only be read by 1 thread, by time we have 2nd thread, i value becomes 2 , so we can get 2 2 not 1 1
  */

  /*
  output:
  RUN1:
  main thread started, ID = 2
  2 
  3
  4
  6
  5
  RUN2:
  main thread started, ID = 2
  3
  3
  4
  5
  6
  */
}