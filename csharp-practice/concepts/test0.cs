public static class Test
{
  public static void Run()
  {
    string [] files = ["a.txt", "b.txt", "c.txt"];
    for(int i=0;i<files.Length;i++)
    {
      new Thread(() => {Console.WriteLine(files[i]);}).Start();
    }
  }
  /*
  Observation:
  in the for loop, threads are created, and as we are using varibale i
  a closure will be created at heap with i field,also files would be in closure object
  if thread doesn't execute immediately, and loop runs --> i value changes
  whenever thread executes, it reads current i, which gets updated by loop itself
  so two threads may read same i
  but we wanted to read different files in different threads, parallely, but we may read same file in different threads
  note:at last i value becomes i=3, its out of bound -> runtime error
  */

  /*
  output:
  Unhandled exception. System.IndexOutOfRangeException: Index was outside the bounds of the array.
  why? -> thread executed after value of i became 3
  */
}