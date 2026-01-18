using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using GymAppBusiness.Abstract;
using GymAppBusiness.Exceptions;
using GymAppDataAccess.Abstract;
using GymAppDataAccess.Context;
using GymAppEntities;

namespace GymAppBusiness.Concrete
{
    public class MemberManager : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly GymDbContext _context;

        public MemberManager(IMemberRepository memberRepository, GymDbContext context)
        {
            _memberRepository = memberRepository;
            _context = context;
        }

        public void TAdd(Member member)
        {
            // Ad validasyonu
            if (string.IsNullOrWhiteSpace(member.FirstName))
                throw new ValidationException("Ad bos olamaz.");
            
            if (member.FirstName.Length < 2)
                throw new ValidationException("Ad en az 2 karakter olmali.");

            // Soyad validasyonu
            if (string.IsNullOrWhiteSpace(member.LastName))
                throw new ValidationException("Soyad bos olamaz.");

            if (member.LastName.Length < 2)
                throw new ValidationException("Soyad en az 2 karakter olmali.");

            // Email validasyonu (opsiyonel ama format kontrolu)
            if (!string.IsNullOrWhiteSpace(member.Email))
            {
                if (!IsValidEmail(member.Email))
                    throw new ValidationException("Gecersiz email formati. Ornek: isim@domain.com");

                // Email unique kontrolu
                if (_context.Members.Any(m => m.Email != null && m.Email.ToLower() == member.Email.ToLower()))
                    throw new ValidationException("Bu email adresi zaten kayitli.");
            }

            // Telefon validasyonu (opsiyonel ama format kontrolu)
            if (!string.IsNullOrWhiteSpace(member.Phone))
            {
                if (!IsValidPhone(member.Phone))
                    throw new ValidationException("Gecersiz telefon formati. 10-11 haneli rakam giriniz. Ornek: 05321234567");
            }

            // MemberCode otomatik uret
            member.MemberCode = GenerateMemberCode();
            member.RegistrationDate = DateTime.Now;

            _memberRepository.Add(member);
        }

        public void TUpdate(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FirstName))
                throw new ValidationException("Ad bos olamaz.");
            
            if (string.IsNullOrWhiteSpace(member.LastName))
                throw new ValidationException("Soyad bos olamaz.");

            // Email validasyonu
            if (!string.IsNullOrWhiteSpace(member.Email))
            {
                if (!IsValidEmail(member.Email))
                    throw new ValidationException("Gecersiz email formati.");

                // Email unique kontrolu (kendi emaili haric)
                if (_context.Members.Any(m => m.Id != member.Id && m.Email != null && m.Email.ToLower() == member.Email.ToLower()))
                    throw new ValidationException("Bu email adresi baska bir uyeye ait.");
            }

            // Telefon validasyonu
            if (!string.IsNullOrWhiteSpace(member.Phone))
            {
                if (!IsValidPhone(member.Phone))
                    throw new ValidationException("Gecersiz telefon formati.");
            }

            _memberRepository.Update(member);
        }

        public void TDelete(Member member) => _memberRepository.Delete(member);

        public void TDelete(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member == null)
                throw new NotFoundException("Uye bulunamadi.");
            
            _memberRepository.Delete(member);
        }

        public Member TGetById(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member == null)
                throw new NotFoundException("Uye bulunamadi.");
            return member;
        }

        public List<Member> TGetAll() => _memberRepository.GetAll();

        public List<Member> TGetByFilter(Expression<Func<Member, bool>> filter) 
            => _memberRepository.GetByFilter(filter);

        /// <summary>
        /// Email format kontrolu
        /// </summary>
        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Basit regex: xxx@xxx.xxx
            var pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email.Trim(), pattern);
        }

        /// <summary>
        /// Telefon format kontrolu (sadece rakam, 10-11 hane)
        /// </summary>
        private static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Sadece rakamlari al
            var digitsOnly = Regex.Replace(phone, @"[^\d]", "");
            
            // 10-11 hane olmali (0532... veya 532...)
            return digitsOnly.Length >= 10 && digitsOnly.Length <= 11;
        }

        /// <summary>
        /// BiruniGYM-0000 formatinda benzersiz MemberCode uretir
        /// </summary>
        private string GenerateMemberCode()
        {
            const string prefix = "BiruniGYM-";
            const int maxRetries = 3;

            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                var allCodes = _context.Members
                    .Where(m => m.MemberCode.StartsWith(prefix))
                    .Select(m => m.MemberCode)
                    .ToList();

                int nextNumber = 0;
                
                if (allCodes.Any())
                {
                    var maxNumber = allCodes
                        .Select(code => 
                        {
                            var numPart = code.Replace(prefix, "");
                            return int.TryParse(numPart, out int num) ? num : 0;
                        })
                        .Max();
                    
                    nextNumber = maxNumber + 1;
                }

                if (nextNumber > 9999)
                    throw new BusinessException("Maksimum uye kapasitesine ulasildi (9999).");

                var newCode = $"{prefix}{nextNumber:D4}";

                if (!_context.Members.Any(m => m.MemberCode == newCode))
                    return newCode;
            }

            throw new BusinessException("MemberCode olusturulamadi. Lutfen tekrar deneyin.");
        }
    }
}