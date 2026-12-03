using Claritycodex.DTOs.Attendance;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class AttendanceService : IAttendanceService
    { 
        private readonly IAttendanceRepository attrepo;
        public AttendanceService(IAttendanceRepository repo)
        {
            attrepo = repo;
        }

        public async Task<List<AttendanceDto>> GetAttendanceByStudentCodeAsync(string studentcode)
        {
            var std = await attrepo.GetAttendanceByStudentCodeAsync(studentcode);
            return std.Select(a => new AttendanceDto
            {
                Id = a.Id,
                StudentCode = a.Student.StudentCode,
                StudentName = a.Student.Name,
                Date = a.Date,
                Status = a.Status,
                MarkedAt = a.MarkedAt,
                Remarks = a.Remarks
            }).ToList();
        }

        public async Task<List<AttendanceDto>> GetAttendanceAsync()
        {
            var getatd = await attrepo.GetAllAsync();

            return getatd.Select(a => new AttendanceDto
            {
                Id = a.Id,
                StudentCode = a.Student.StudentCode,
                StudentName = a.Student.Name,
                Date = a.Date,
                Status = a.Status,
                MarkedAt = a.MarkedAt,
                Remarks = a.Remarks
            }).ToList();
        }

        public async Task<AttendanceResponseDto> MarkAttendanceAsync(AttendanceCreateDto dto)
        {
            var attd = await attrepo.GetStudentByCodeAsync(dto.StudentCode);
            if(attd == null)
            {
                return new AttendanceResponseDto
                {
                    success = false,
                    message = "No Students found"
                };
            }

            var exists = await attrepo.IsAttendanceExistsAsync(attd.Id, dto.Date);

            if (exists)
            {
                return new AttendanceResponseDto
                {
                    success = false,
                    message = "Attendance already marked for this date"
                };
            }
            var attendance = new Attendance
            {
                StudentId = attd.Id,
                Date = dto.Date,
                Status = dto.Status,
                MarkedAt = DateTime.Now,
                Remarks = dto.Remarks
            };

            await attrepo.AddAsync(attendance);
            return new AttendanceResponseDto
            {
                success = true,
                message = "Attendance saved successfully"
            };

        }

        public async Task<List<AttendanceDto>> GetAttendanceByDateAsync(DateOnly date)
        {
            var res = await attrepo.GetAttendanceByDateAsync(date);
            return res.Select(a => new AttendanceDto
            {
                Id = a.Id,
                StudentCode = a.Student.StudentCode,
                StudentName = a.Student.Name,
                Date = a.Date,
                Status = a.Status,
                MarkedAt = a.MarkedAt,
                Remarks = a.Remarks

            }).ToList();
        }

        public async Task<AttendanceDto> GetAttendanceByDateStudentAsync(string studentcode, DateOnly date)
        {
            var res = await attrepo.GetAttendanceByStudentCodeAndDateAsync(studentcode, date);
            if (res == null)
            {
                return null;
            }

            return new AttendanceDto
            {
                Id = res.Id,
                StudentCode = res.Student.StudentCode,
                StudentName = res.Student.Name,
                Date = res.Date,
                Status = res.Status,
                MarkedAt = res.MarkedAt,
                Remarks = res.Remarks
            };

        }

        public async Task<AttendanceResponseDto> UpdateAttendanceAsync(int id, AttendanceUpdateDto dto)
        {
            var res = await attrepo.GetAttendanceByIdAsync(id);
            if(res == null)
            {
                return new AttendanceResponseDto
                {
                    success = false,
                    message = "No Attendance data has found"
                };
            }

            res.Status = dto.Status;
            res.Remarks = dto.Remarks;

            await attrepo.UpdateAsync(res);
            return new AttendanceResponseDto
            {
                success = true,
                message = "Attendance updatedd successfully"
            };
        }

        public async Task<AttendanceResponseDto> DeleteAttendanceAsync(int id)
        {
            var res = await attrepo.GetAttendanceByIdAsync(id);

            if (res == null)
            {
                return new AttendanceResponseDto
                {
                    success = false,
                    message = "Attendance record not found"
                };
            }

            await attrepo.DeleteAsync(res);

            return new AttendanceResponseDto
            {
                success = true,
                message = "Attendance deleted successfully"
            };
        }

        public async Task<List<AttendanceDto>> GetAttendanceByParentUserIdAsync(int userid)
        {
            var res = await attrepo.GetAttendanceByParentUserIdAsync(userid);

            return res.Select(a => new AttendanceDto
            {
                Id = a.Id,
                StudentCode = a.Student.StudentCode,
                StudentName = a.Student.Name,
                Date = a.Date,
                Status = a.Status,
                MarkedAt = a.MarkedAt,
                Remarks = a.Remarks
            }).ToList();
        }
    }
}
