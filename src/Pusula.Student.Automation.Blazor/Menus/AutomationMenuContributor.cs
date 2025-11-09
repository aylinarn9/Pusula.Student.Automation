using Microsoft.Extensions.DependencyInjection;
using Pusula.Student.Automation.Localization;
using Pusula.Student.Automation.MultiTenancy;
using System.Threading.Tasks;
using Volo.Abp.Identity.Blazor;
using Volo.Abp.SettingManagement.Blazor.Menus;
using Volo.Abp.TenantManagement.Blazor.Navigation;
using Volo.Abp.UI.Navigation;
using Volo.Abp.Users;

namespace Pusula.Student.Automation.Blazor.Menus;

public class AutomationMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var administration = context.Menu.GetAdministration();
        var l = context.GetLocalizer<AutomationResource>();

        context.Menu.Items.Insert(
            0,
            new ApplicationMenuItem(
                AutomationMenus.Home,
                l["Menu:Home"],
                "/",
                icon: "fas fa-home",
                order: 0
            ));

        var currentUser = context.ServiceProvider.GetRequiredService<ICurrentUser>();
        if (currentUser.IsInRole("admin"))
        {
            context.Menu.AddItem(
                new ApplicationMenuItem(
                    "Courses",
                    "📚 Ders Yönetimi",
                    url: "/courses",
                    icon: "fa fa-book"
                )
            );
            //ogretmen listesi
            context.Menu.AddItem(
                new ApplicationMenuItem(
                    "Teachers",
                    "👩‍🏫 Öğretmen Listesi",
                    url: "/teachers",
                    icon: "fa fa-chalkboard-teacher"
                 )
             );
        }

        //  Öğrenci listesi

        if (currentUser.IsInRole("admin") || currentUser.IsInRole("Teacher"))
        {
            context.Menu.AddItem(
            new ApplicationMenuItem(
                "Students",
                "📋 ÖğrenciList",
                url: "/students",
                icon: "fa fa-user-graduate"
            )
        );

        }

            // (Sadece Teacher)
            if (currentUser.IsInRole("Teacher"))
            {
                context.Menu.AddItem(
                    new ApplicationMenuItem(
                        "TeacherCourses",
                        "🗓️ Derslerim",
                        url: "/teachercourses",
                        icon: "fa fa-calendar-alt"
                    )
                );

                context.Menu.AddItem(
                    new ApplicationMenuItem(
                     "StudentCourseMapping",
                     "👨‍🎓 Öğrenci–Ders Atama",
                     url: "/studentcourse-mapping",
                     icon: "fa fa-link"
                    )
                 );

                context.Menu.AddItem(
                    new ApplicationMenuItem(
                    "StudentComments",
                    "💬Student-Course",
                     url: "/student-comments",
                     icon: "fa fa-comments"
                     )
                 );

            }
            // Sadece Ogrenci

            if (currentUser.IsInRole("Student"))
            {
                // 🧾 Akademik bilgiler 
                context.Menu.AddItem(
                    new ApplicationMenuItem(
                        "StudentPerformance",
                        "📊 Ogrenci Detay",
                        url: "/student-performance",
                        icon: "fa fa-chart-line"
                    )
                );



            }

        
        if (MultiTenancyConsts.IsEnabled)
        {
            administration.SetSubItemOrder(TenantManagementMenuNames.GroupName, 1);
        }
        else
        {
            administration.TryRemoveMenuItem(TenantManagementMenuNames.GroupName);
        }

        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 2);
        administration.SetSubItemOrder(SettingManagementMenus.GroupName, 3);

        return Task.CompletedTask;
    }
}
