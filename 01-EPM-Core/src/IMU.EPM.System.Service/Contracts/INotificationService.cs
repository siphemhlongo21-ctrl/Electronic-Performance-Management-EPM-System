using IMU.EPM.System.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service.Contracts
{
  public interface INotificationService
  {
    NewCommerNotificationDTO GetNewCommerNotification(int newCommerNotificationId);
    NewCommerNotificationView GetNewCommerNotifications(string managerServiceNumber, int start, int numberOfRecords);
    void DeleteNewCommerNotification(int newCommerNotificationId);
    Task RelayNewCommerNotificationAsync(NewCommerNotificationDTO newCommerDto);
    Task ScheduleMeetingAsync(ScheduleDTO scheduleDTO);
    Task DeleteMeetingSchedule(int scheduleId);
    IEnumerable<ScheduleDTO> GetMySchedule(string serviceNumber);
    byte[] GetVCard(int scheduleId);
  }
}
