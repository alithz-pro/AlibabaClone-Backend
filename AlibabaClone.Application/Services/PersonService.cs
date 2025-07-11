using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Framework.Interfaces;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Services
{
    public class PersonService : IPersonService
    {
        #region [ - Ctor - ]
        public PersonService(IPersonRepository personRepository,
                             IAccountRepository accountRepository,
                             IUnitOfWork unitOfWork,
                             IMapper mapper)
        {
            _personRepository = personRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }                    
        #endregion

        #region [ - Fields - ]
        private readonly IPersonRepository _personRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        #endregion

        #region [ - Methods - ]

        #region [ - UpsertAccountPersonAsync(Guid accountId, PersonDTO personDTO) - ]
        public async Task<Result<Guid>> UpsertAccountPersonAsync(Guid accountId, PersonDTO personDTO)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return Result<Guid>.Error(Guid.Empty, "Person not found");

            Person person;
            if (account.PersonId.HasValue)
            {
                person = await _personRepository.GetByIdAsync(account.PersonId.Value);
                _mapper.Map(personDTO, person);
                person.CreatorAccountId = accountId;
                person.Id = account.PersonId.Value;
                _personRepository.Update(person);
            }
            else
            {
                person = _mapper.Map<Person>(personDTO);
                person.CreatorAccountId = accountId;
                await _personRepository.AddAsync(person);
            }

            await _unitOfWork.SaveChangesAsync();

            account.PersonId = person.Id;
            _accountRepository.Update(account);
            await _unitOfWork.SaveChangesAsync();

            return Result<Guid>.Success(person.Id);
        }
        #endregion

        #region [ - UpsertPersonAsync(Guid accountId, PersonDTO personDTO) - ]
        public async Task<Result<Guid>> UpsertPersonAsync(Guid accountId, PersonDTO personDTO)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if(account == null) return Result<Guid>.Error(Guid.Empty, "Account not found");

            Person person = 
                (await _personRepository
                .FindAsync(a => a.IdNumber == personDTO.IdNumber && a.CreatorAccountId == personDTO.CreatorAccountId))
                .FirstOrDefault();

            if (person != null)
            {
                if (personDTO.Id != person.Id)
                {
                    return Result<Guid>.Error(Guid.Empty, "A person with this id number exists");
                }

                _mapper.Map(personDTO, person);
                person.CreatorAccountId = accountId;
                _personRepository.Update(person);
            }
            else
            {
                person = _mapper.Map<Person>(personDTO);
                person.CreatorAccountId = accountId;
                await _personRepository.AddAsync(person);
            }

            await _unitOfWork.SaveChangesAsync();

            return Result<Guid>.Success(person.Id);
        }
        #endregion

        #endregion
    }
}
