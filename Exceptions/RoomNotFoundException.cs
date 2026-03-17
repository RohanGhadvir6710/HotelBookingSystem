using System;

namespace dotnetapp.Exceptions
{
  public class RoomNotFoundException : Exception
  {
    public RoomNotFoundException():base()
    {
        
    }

    public RoomNotFoundException(string message):base(message)
    {
        
    }
  }  

}
