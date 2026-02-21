using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCourseApi.Data;
using StudentCourseApi.DTOs.Students;
using StudentCourseApi.Models;

namespace StudentCourseApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StudentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetAll()
    {
        var students = await _context.Students
            .Select(s => new StudentResponseDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth
            })
            .ToListAsync();

        return Ok(students);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StudentResponseDto>> Get(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
            return NotFound();

        return Ok(new StudentResponseDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth
        });
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create(StudentCreateDto dto)
    {
        if (await _context.Students.AnyAsync(s => s.Email == dto.Email))
            return BadRequest("Email already exists.");

        var student = new Student
        {
            FullName = dto.FullName,
            Email = dto.Email,
            DateOfBirth = dto.DateOfBirth
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = student.Id }, new StudentResponseDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, StudentUpdateDto dto)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
            return NotFound();

        student.FullName = dto.FullName;
        student.Email = dto.Email;
        student.DateOfBirth = dto.DateOfBirth;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
            return NotFound();

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class StudentUpdateDto
{
    internal DateTime DateOfBirth;
    internal string Email;
    internal string FullName;
}