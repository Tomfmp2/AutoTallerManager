import React from 'react';

export interface IconProps extends React.SVGProps<SVGSVGElement> {
  size?: number | string;
}

export const X = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-x"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M18 6 6 18" />
  <path d="m6 6 12 12" />
</svg>

);

export const Calendar = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-calendar"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M8 2v4" />
  <path d="M16 2v4" />
  <rect width="18" height="18" x="3" y="4" rx="2" />
  <path d="M3 10h18" />
</svg>

);

export const Clock = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-clock"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <circle cx="12" cy="12" r="10" />
  <polyline points="12 6 12 12 16 14" />
</svg>

);

export const Wrench = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-wrench"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M14.7 6.3a1 1 0 0 0 0 1.4l1.6 1.6a1 1 0 0 0 1.4 0l3.77-3.77a6 6 0 0 1-7.94 7.94l-6.91 6.91a2.12 2.12 0 0 1-3-3l6.91-6.91a6 6 0 0 1 7.94-7.94l-3.76 3.76z" />
</svg>

);

export const User = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-user"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M19 21v-2a4 4 0 0 0-4-4H9a4 4 0 0 0-4 4v2" />
  <circle cx="12" cy="7" r="4" />
</svg>

);

export const Globe = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-globe"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <circle cx="12" cy="12" r="10" />
  <path d="M12 2a14.5 14.5 0 0 0 0 20 14.5 14.5 0 0 0 0-20" />
  <path d="M2 12h20" />
</svg>

);

export const Bell = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-bell"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M6 8a6 6 0 0 1 12 0c0 7 3 9 3 9H3s3-2 3-9" />
  <path d="M10.3 21a1.94 1.94 0 0 0 3.4 0" />
</svg>

);

export const Check = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-check"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M20 6 9 17l-5-5" />
</svg>

);

export const Trash2 = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-trash-2"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M3 6h18" />
  <path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6" />
  <path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2" />
  <line x1="10" x2="10" y1="11" y2="17" />
  <line x1="14" x2="14" y1="11" y2="17" />
</svg>

);

export const CalendarX = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-calendar-x"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M8 2v4" />
  <path d="M16 2v4" />
  <rect width="18" height="18" x="3" y="4" rx="2" />
  <path d="M3 10h18" />
  <path d="m14 14-4 4" />
  <path d="m10 14 4 4" />
</svg>

);

export const Car = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-car"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M19 17h2c.6 0 1-.4 1-1v-3c0-.9-.7-1.7-1.5-1.9C18.7 10.6 16 10 16 10s-1.3-1.4-2.2-2.3c-.5-.4-1.1-.7-1.8-.7H5c-.6 0-1.1.4-1.4.9l-1.4 2.9A3.7 3.7 0 0 0 2 12v4c0 .6.4 1 1 1h2" />
  <circle cx="7" cy="17" r="2" />
  <path d="M9 17h6" />
  <circle cx="17" cy="17" r="2" />
</svg>

);

export const LayoutDashboard = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-layout-dashboard"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <rect width="7" height="9" x="3" y="3" rx="1" />
  <rect width="7" height="5" x="14" y="3" rx="1" />
  <rect width="7" height="9" x="14" y="12" rx="1" />
  <rect width="7" height="5" x="3" y="16" rx="1" />
</svg>

);

export const Users = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-users"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" />
  <circle cx="9" cy="7" r="4" />
  <path d="M22 21v-2a4 4 0 0 0-3-3.87" />
  <path d="M16 3.13a4 4 0 0 1 0 7.75" />
</svg>

);

export const CalendarClock = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-calendar-clock"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M21 7.5V6a2 2 0 0 0-2-2H5a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h3.5" />
  <path d="M16 2v4" />
  <path d="M8 2v4" />
  <path d="M3 10h5" />
  <path d="M17.5 17.5 16 16.3V14" />
  <circle cx="16" cy="16" r="6" />
</svg>

);

export const Settings = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-settings"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M12.22 2h-.44a2 2 0 0 0-2 2v.18a2 2 0 0 1-1 1.73l-.43.25a2 2 0 0 1-2 0l-.15-.08a2 2 0 0 0-2.73.73l-.22.38a2 2 0 0 0 .73 2.73l.15.1a2 2 0 0 1 1 1.72v.51a2 2 0 0 1-1 1.74l-.15.09a2 2 0 0 0-.73 2.73l.22.38a2 2 0 0 0 2.73.73l.15-.08a2 2 0 0 1 2 0l.43.25a2 2 0 0 1 1 1.73V20a2 2 0 0 0 2 2h.44a2 2 0 0 0 2-2v-.18a2 2 0 0 1 1-1.73l.43-.25a2 2 0 0 1 2 0l.15.08a2 2 0 0 0 2.73-.73l.22-.39a2 2 0 0 0-.73-2.73l-.15-.08a2 2 0 0 1-1-1.74v-.5a2 2 0 0 1 1-1.74l.15-.09a2 2 0 0 0 .73-2.73l-.22-.38a2 2 0 0 0-2.73-.73l-.15.08a2 2 0 0 1-2 0l-.43-.25a2 2 0 0 1-1-1.73V4a2 2 0 0 0-2-2z" />
  <circle cx="12" cy="12" r="3" />
</svg>

);

export const LogOut = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-log-out"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4" />
  <polyline points="16 17 21 12 16 7" />
  <line x1="21" x2="9" y1="12" y2="12" />
</svg>

);

export const Package = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-package"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="m7.5 4.27 9 5.15" />
  <path d="M21 8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16Z" />
  <path d="m3.3 7 8.7 5 8.7-5" />
  <path d="M12 22V12" />
</svg>

);

export const ClipboardList = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-clipboard-list"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <rect width="8" height="4" x="8" y="2" rx="1" ry="1" />
  <path d="M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2" />
  <path d="M12 11h4" />
  <path d="M12 16h4" />
  <path d="M8 11h.01" />
  <path d="M8 16h.01" />
</svg>

);

export const CheckSquare = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-check-square"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="m9 11 3 3L22 4" />
  <path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11" />
</svg>

);

export const Search = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-search"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <circle cx="11" cy="11" r="8" />
  <path d="m21 21-4.3-4.3" />
</svg>

);

export const XCircle = ({ size = 24, className, ...props }: IconProps) => (
  <svg {...props} width={size || 24} height={size || 24} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" className={`lucide lucide-x-circle ${className || ''}`}><circle cx="12" cy="12" r="10"/><path d="m15 9-6 6"/><path d="m9 9 6 6"/></svg>
);

export const Tag = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-tag"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M12.586 2.586A2 2 0 0 0 11.172 2H4a2 2 0 0 0-2 2v7.172a2 2 0 0 0 .586 1.414l8.704 8.704a2.426 2.426 0 0 0 3.42 0l6.58-6.58a2.426 2.426 0 0 0 0-3.42z" />
  <circle cx="7.5" cy="7.5" r=".5" fill="currentColor" />
</svg>

);

export const DollarSign = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-dollar-sign"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <line x1="12" x2="12" y1="2" y2="22" />
  <path d="M17 5H9.5a3.5 3.5 0 0 0 0 7h5a3.5 3.5 0 0 1 0 7H6" />
</svg>

);

export const TrendingUp = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-trending-up"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <polyline points="22 7 13.5 15.5 8.5 10.5 2 17" />
  <polyline points="16 7 22 7 22 13" />
</svg>

);

export const Plus = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-plus"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M5 12h14" />
  <path d="M12 5v14" />
</svg>

);

export const Edit2 = ({ size = 24, className, ...props }: IconProps) => (
  <svg {...props} width={size || 24} height={size || 24} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" className={`lucide lucide-edit-2 ${className || ''}`}><path d="M17 3a2.828 2.828 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5L17 3z"/></svg>
);

export const Box = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-box"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M21 8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16Z" />
  <path d="m3.3 7 8.7 5 8.7-5" />
  <path d="M12 22V12" />
</svg>

);

export const AlertCircle = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-alert-circle"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <circle cx="12" cy="12" r="10" />
  <line x1="12" x2="12" y1="8" y2="12" />
  <line x1="12" x2="12.01" y1="16" y2="16" />
</svg>

);

export const CheckCircle2 = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-check-circle-2"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <circle cx="12" cy="12" r="10" />
  <path d="m9 12 2 2 4-4" />
</svg>

);

export const Filter = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-filter"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <polygon points="22 3 2 3 10 12.46 10 19 14 21 14 12.46 22 3" />
</svg>

);

export const ArrowDownUp = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-arrow-down-up"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="m3 16 4 4 4-4" />
  <path d="M7 20V4" />
  <path d="m21 8-4-4-4 4" />
  <path d="M17 4v16" />
</svg>

);

export const Shield = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-shield"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M20 13c0 5-3.5 7.5-7.66 8.95a1 1 0 0 1-.67-.01C7.5 20.5 4 18 4 13V6a1 1 0 0 1 1-1c2 0 4.5-1.2 6.24-2.72a1.17 1.17 0 0 1 1.52 0C14.51 3.81 17 5 19 5a1 1 0 0 1 1 1z" />
</svg>

);

export const UserX = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-user-x"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" />
  <circle cx="9" cy="7" r="4" />
  <line x1="17" x2="22" y1="8" y2="13" />
  <line x1="22" x2="17" y1="8" y2="13" />
</svg>

);

export const CheckCircle = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-check-circle"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M22 11.08V12a10 10 0 1 1-5.93-9.14" />
  <path d="m9 11 3 3L22 4" />
</svg>

);

export const Hash = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-hash"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <line x1="4" x2="20" y1="9" y2="9" />
  <line x1="4" x2="20" y1="15" y2="15" />
  <line x1="10" x2="8" y1="3" y2="21" />
  <line x1="16" x2="14" y1="3" y2="21" />
</svg>

);

export const Info = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-info"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <circle cx="12" cy="12" r="10" />
  <path d="M12 16v-4" />
  <path d="M12 8h.01" />
</svg>

);

export const Activity = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-activity"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M22 12h-4l-3 9L9 3l-3 9H2" />
</svg>

);

export const PenTool = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-pen-tool"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="m12 19 7-7 3 3-7 7-3-3z" />
  <path d="m18 13-1.5-7.5L2 2l3.5 14.5L13 18l5-5z" />
  <path d="m2 2 7.586 7.586" />
  <circle cx="11" cy="11" r="2" />
</svg>

);

export const ChevronRight = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-chevron-right"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="m9 18 6-6-6-6" />
</svg>

);

export const FileText = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-file-text"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M15 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7Z" />
  <path d="M14 2v4a2 2 0 0 0 2 2h4" />
  <path d="M10 9H8" />
  <path d="M16 13H8" />
  <path d="M16 17H8" />
</svg>

);

export const Mail = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-mail"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <rect width="20" height="16" x="2" y="4" rx="2" />
  <path d="m22 7-8.97 5.7a1.94 1.94 0 0 1-2.06 0L2 7" />
</svg>

);

export const Phone = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-phone"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7A2 2 0 0 1 22 16.92z" />
</svg>

);

export const BadgeCheck = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-badge-check"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M3.85 8.62a4 4 0 0 1 4.78-4.77 4 4 0 0 1 6.74 0 4 4 0 0 1 4.78 4.78 4 4 0 0 1 0 6.74 4 4 0 0 1-4.77 4.78 4 4 0 0 1-6.75 0 4 4 0 0 1-4.78-4.77 4 4 0 0 1 0-6.76Z" />
  <path d="m9 12 2 2 4-4" />
</svg>

);

export const Minus = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-minus"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M5 12h14" />
</svg>

);

export const ChevronDown = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-chevron-down"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="m6 9 6 6 6-6" />
</svg>

);

export const ChevronUp = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-chevron-up"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="m18 15-6-6-6 6" />
</svg>

);

export const Play = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-play"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <polygon points="5 3 19 12 5 21 5 3" />
</svg>

);

export const MapPin = ({ size = 24, className, ...props }: IconProps) => (
  
<svg {...props}
  className="lucide lucide-map-pin"
  xmlns="http://www.w3.org/2000/svg"
  width={size || 24}
  height={size || 24}
  viewBox="0 0 24 24"
  fill="none"
  stroke="currentColor"
  strokeWidth="2"
  strokeLinecap="round"
  strokeLinejoin="round"
>
  <path d="M20 10c0 6-8 12-8 12s-8-6-8-12a8 8 0 0 1 16 0Z" />
  <circle cx="12" cy="10" r="3" />
</svg>

);

