using AutoMapper;
using cf.Application.DTOs.CategoryDtos;
using cf.Application.DTOs.MenuItemDtos;
using cf.Application.DTOs.ResponseDtos;
using cf.Application.DTOs.ResponseDtos.DeleteResponseDto;
using cf.Application.Interfaces;
using cf.Application.Services.Abstract;
using cf.Domain.Entities;
using FluentValidation;

namespace cf.Application.Services.Concrete
{
    public class CategoryService : ICategoryServices
    {
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IMenuItemRepository _menuItemRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateCategoryDto> _createCategoryValidator;
        private readonly IValidator<UpdateCategoryDto> _updateCategoryValidator;
        private readonly IResponseFactory _responseFactory;

        public CategoryService(IGenericRepository<Category> categoryRepository,
            IMenuItemRepository menuItemRepository,
            IMapper mapper,
            IValidator<CreateCategoryDto> createCategoryValidator,
            IValidator<UpdateCategoryDto> updateCategoryValidator,
            IResponseFactory responseFactory)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _createCategoryValidator = createCategoryValidator;
            _updateCategoryValidator = updateCategoryValidator;
            _responseFactory = responseFactory;
            _menuItemRepository = menuItemRepository;
        }
        public async Task<ResponseDto> AddCategory(CreateCategoryDto dto)
        {
            try
            {
                var validate = await _createCategoryValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var value = _mapper.Map<Category>(dto);
                await _categoryRepository.AddAsync(value);
                return _responseFactory.Success("Elave edildi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }

        public async Task<ResponseDto> DeleteCategory(int id)
        {
            try
            {

                var values = await _categoryRepository.GetByIdAsync(id);
                if (values == null)
                {
                    return _responseFactory.FailNotFound("Kategori yoxdur");
                }
                await _categoryRepository.DeleteAsync(values);
                return _responseFactory.Success("Kategori silindi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }

        }

        public async Task<ResponseDto<List<ResultCategoryDto>>> GetAllCategories()
        {
            try
            {
                var values = await _categoryRepository.GetAllAsync();
                if (values.Count == 0)
                {
                    return _responseFactory.FailListNotFound<ResultCategoryDto>("Kataqori yoxdur");
                }
                var result = _mapper.Map<List<ResultCategoryDto>>(values);
                return _responseFactory.SuccessList<ResultCategoryDto>(result);
            }
            catch (Exception)
            {
                return _responseFactory.FailList<ResultCategoryDto>();
            }
        }

        public async Task<ResponseDto<List<ResultCategoriesWithMenuDto>>> GetCategoriesWithMenuItem()
        {
            try
            {
                var categories = await _categoryRepository.GetAllAsync();

                if (categories.Count == 0)
                {
                    return _responseFactory.FailListNotFound<ResultCategoriesWithMenuDto>();
                }
                var result = _mapper.Map<List<ResultCategoriesWithMenuDto>>(categories);
                foreach (var item in result)
                {
                    var listMenuItems = await _menuItemRepository.GetMenuItemFilterCategoryIdAsync(item.Id);
                    var newList = _mapper.Map<List<CategoriesMenuItemDto>>(listMenuItems);
                    item.MenuItems = newList;
                }
                return _responseFactory.SuccessList(result);
            }
            catch (Exception)
            {

                return _responseFactory.FailList<ResultCategoriesWithMenuDto>();
            }
        }

        public async Task<ResponseDto<DetailCategoryDto>> GetCategoryById(int id)
        {
            try
            {
                var value = await _categoryRepository.GetByIdAsync(id);
                if (value == null)
                {
                    return _responseFactory.FailNotFound<DetailCategoryDto>("Kategori yoxdur");
                }
                var menuItems = await _menuItemRepository.GetMenuItemFilterCategoryIdAsync(id);
               
                var valMap = _mapper.Map<DetailCategoryDto>(value);
                var newList = _mapper.Map<List<CategoriesMenuItemDto>>(menuItems);
                valMap.MenuItems = newList;
                return _responseFactory.Success<DetailCategoryDto>(valMap);
            }
            catch (Exception)
            {
                return _responseFactory.Fail<DetailCategoryDto>();
            }

        }

        public async Task<ResponseDto> UpdateCategory(UpdateCategoryDto dto)
        {
            try
            {
                var validate = await _updateCategoryValidator.ValidateAsync(dto);
                if (!validate.IsValid)
                {
                    return _responseFactory.FailValidation(validate);
                }
                var categoru = await _categoryRepository.GetByIdAsync(dto.Id);
                if (categoru == null)
                {
                    return _responseFactory.FailNotFound("melumat yoxdur");
                }
                var value = _mapper.Map(dto, categoru);
                await _categoryRepository.UpdateAsync(value);
                return _responseFactory.Success("Duzelis edildi");
            }
            catch (Exception)
            {
                return _responseFactory.Fail();
            }
        }
    }
}
