using System;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    public string Email { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    public string Message { get; set; }
}
