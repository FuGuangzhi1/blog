import { animate, style, transition, trigger } from '@angular/animations';


export const AnimationHomeRoute =
  trigger("routeAnimations", [
    // 指定入场动画 注意: 字符串两边不能有空格, 箭头两边可以有也可以没有空格
    transition('* <=> *', [
      // 指定元素未入场前的样式
      style({ opacity: 0, transform: "translateY(40px)" }),
      // 指定元素入场后的样式及运动参数
      animate(250, style({ opacity: 1, transform: "translateY(0)" }))
    ]),
    // 指定出场动画
    transition('* <=> *', [
      // 指定元素出场后的样式和运动参数
      animate(600, style({ opacity: 0, transform: "translateX(100%)" }))
    ])
  ])
export const AnimationLoginAndRegisterRoute = [
  trigger(
    'enterAnimation', [
    transition(':enter', [
      style({
        position: 'absolute',
        top: ' 50%',
        right: '80px'
      }),
      style({ transform: 'translate(0, -150%)', opacity: 0 }),
      animate('500ms', style({ transform: 'translate(0, -50%)', opacity: 1 }))
    ]),
    transition(':leave', [
      style({
        position: 'absolute',
        top: ' 50%',
        right: '80px'
      }),
      style({ transform: ' translate(0, -50%)', opacity: 1 }),
      animate('500ms', style({ transform: 'translate(0, 150%)', opacity: 0 }))
    ])
  ]
  )
]
