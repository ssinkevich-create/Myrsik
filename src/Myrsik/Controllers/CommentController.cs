using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using Myrsik.Data.Interfaces;
using Myrsik.Data.Common;
using Myrsik.ViewModels;
using Myrsik.Data.Models;
using AutoMapper;
using Myrsik.Extensions;

namespace Myrsik.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class CommentController : Controller
    {
        private readonly IOrderCommentRepository _commentRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IIdentificationService _identificationService;
        private readonly IMapper _mapper;

        public CommentController(IMapper mapper, IOrderCommentRepository commentRepository, IOrderRepository orderRepository, IIdentificationService identificationService)
        {
            _mapper = mapper;
            _commentRepository = commentRepository;
            _orderRepository = orderRepository;
            _identificationService = identificationService;
        }

        [HttpGet]
        public IActionResult Index(Guid orderId)
        {
            var comments = _commentRepository.GetAll(orderId).ToList();
            var records = comments.Select(s => new
            {
                s.Id,
                s.Comment,
                Author = s.Author,
                Created = s.Created
            }).ToList();

            return Json(new
            {
                orderId = orderId,
                rows = records
            });
        }

        
        [HttpPost]
        public IActionResult Create(OrderCommentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { Success = false });
            }

            try
            {
                var comment = new OrderComment()
                {
                    Id = Guid.NewGuid(),
                    Comment = model.Comment,
                    OrderId = model.OrderId,
                    UserId = _identificationService.GetUserId()
                };

                _commentRepository.Add(comment);
                comment = _commentRepository.FindById(comment.Id);

                return Json(new { Success = true, Data = _mapper.Map<OrderCommentViewModel>(comment) });
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return Json(new { Success = false, Message = ex.Message });
            }
        }


        [HttpPost]
        public IActionResult Update(OrderCommentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { Success = false });
            }

            var comment = _commentRepository.FindById(model.Id);
            if (comment == null)
            {
                return Json(new { Success = false });
            }

            try
            {
                comment.Comment = model.Comment;
                _commentRepository.Update(comment);
                return Json(new { Success = true, Data = _mapper.Map<OrderCommentViewModel>(comment) });
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return Json(new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Delete(OrderCommentViewModel model)
        {
            var comment = _commentRepository.FindById(model.Id);
            if (comment == null)
            {
                return Json(new { Success = false });
            }

            try
            {
                _commentRepository.Delete(comment);

                return Json(new { Success = true });
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return Json(new { Success = false, Message = ex.Message });
            }
        }
    }
}
