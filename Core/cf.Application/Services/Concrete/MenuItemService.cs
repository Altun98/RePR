using AutoMapper;
using cf.Application.DTOs.MenuItemDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.Interfaces;
using cf.Application.Services.Abstract;
using cf.Domain.Entities;
using FluentValidation;

namespace cf.Application.Services.Concrete
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IGenericRepository<MenuItem> _menuItemRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IMenuItemRepository _menuItemRepository1;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateMenuItemDto> _createMenuItemValidator;
        private readonly IValidator<UpdateMenuItemDto> _updateMenuItemValidator;
        private readonly IResponseFactory _responseFactory;

        public MenuItemService(IGenericRepository<MenuItem> menuItemRepository,
           IGenericRepository<Category> categoryRepository, IMapper mapper,
            IValidator<CreateMenuItemDto> createMenuItemValidator,
            IValidator<UpdateMenuItemDto> updateMenuItemValidator,
            IResponseFactory responseFactory, IMenuItemRepository menuItemRepository1)
        {
            _menuItemRepository = menuItemRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _createMenuItemValidator = createMenuItemValidator;
            _updateMenuItemValidator = updateMenuItemValidator;
            _responseFactory = responseFactory;
            _menuItemRepository1 = menuItemRepository1;
        }

        public async Task<ResponseDto> AddMenuItem(CreateMenuItemDto dto)
        {
            try
            {
                var validate = await _createMenuItemValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var checkCategory = await _categoryRepository.GetByIdAsync(dto.CategoryId);
                if (checkCategory != null)
                {
                    var value = _mapper.Map<MenuItem>(dto);
                    await _menuItemRepository.AddAsync(value);
                    return _responseFactory.Success("Elave edildi");
                }
                return _responseFactory.Fail("daxil edilmis categori movcud deyil");

            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> DeleteMenuItem(int id)
        {
            try
            {
                var menuItem = await _menuItemRepository.GetByIdAsync(id);
                if (menuItem == null)
                {
                    return _responseFactory.FailNotFound("Menu tapilmadi");
                }
                await _menuItemRepository.DeleteAsync(menuItem);
                return _responseFactory.Success("Menu silinid");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }

        }

        public async Task<ResponseDto<List<ResultMenuItemDto>>> GetAllMenuItems()
        {
            try
            {
                var values = await _menuItemRepository.GetAllAsync();
                //var categories = await _categoryRepository.GetAllAsync();
                if (values.Count == 0)
                {
                    return _responseFactory.FailListNotFound<ResultMenuItemDto>("Menu tapilmir");
                }
                var result = _mapper.Map<List<ResultMenuItemDto>>(values);
                return _responseFactory.SuccessList<ResultMenuItemDto>(result);

            }
            catch (Exception)
            {
                return _responseFactory.FailList<ResultMenuItemDto>();
            }

        }

        public async Task<ResponseDto<DetailMenuItemDto>> GetByIdMenuItem(int id)
        {
            try
            {
                var value = await _menuItemRepository.GetByIdAsync(id);
                if (value == null)
                {
                    return _responseFactory.FailNotFound<DetailMenuItemDto>("Menu tapimadi");
                }
                var result = _mapper.Map<DetailMenuItemDto>(value);
                return _responseFactory.Success<DetailMenuItemDto>(result);
            }
            catch (Exception)
            {
                return _responseFactory.Fail<DetailMenuItemDto>();
            }

        }      

        public async Task<ResponseDto> UpdateMenuItem(UpdateMenuItemDto dto)
        {
            try
            {
                var validate = await _updateMenuItemValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var menuitem = await _menuItemRepository.GetByIdAsync(dto.Id);
                if (menuitem == null)
                {
                    return _responseFactory.FailNotFound("Menu Tapilmadi");
                }
                var value = _mapper.Map(dto, menuitem);
                await _menuItemRepository.UpdateAsync(value);
                return _responseFactory.Success("Duzelis edildi");

            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }

        }
    }
}
