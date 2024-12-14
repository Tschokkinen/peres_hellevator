using System;

public class SoulDeliveringArgs : EventArgs
{
    // True if final destination is heaven else false.
    public Destination Destination { get; set; }
    // In line waiting to go to heaven: false if in hell line.
    public Line SoulsLine { get; set; }
}